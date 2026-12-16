using GCFoundation.Components.Enums;
using GCFoundation.Components.Models;
using GCFoundation.Components.Resources;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;

namespace GCFoundation.Components.TagHelpers.FDCP
{
    /// <summary>
    /// A tag helper that renders a step indicator/progress component for multi-step processes.
    /// Displays numbered steps with labels and indicates completed, active, and upcoming steps.
    /// </summary>
    /// <example>
    /// <code>
    /// &lt;fdcp-stepper current-step=&quot;2&quot; heading-tag=&quot;h3&quot;
    ///     steps=&quot;@(new List&lt;StepperStep&gt; { new StepperStep { StepNumber = 1, Label = &quot;Step One&quot;, DisplayMode = StepperStepDisplayMode.Number }, new StepperStep { StepNumber = 2, Label = &quot;Step Two&quot;, DisplayMode = StepperStepDisplayMode.Number }, new StepperStep { StepNumber = 3, Label = &quot;Step Three&quot;, DisplayMode = StepperStepDisplayMode.Number } })&quot;&gt;
    /// &lt;/fdcp-stepper&gt;
    /// </code>
    /// </example>
    [HtmlTargetElement("fdcp-stepper")]
    public class FDCPStepperTagHelper : TagHelper
    {
        /// <summary>
        /// Gets or sets the current active step number (1-based index).
        /// </summary>
        public int CurrentStep { get; set; } = 1;

        /// <summary>
        /// Gets or sets whether focus moves to the active step when the page loads, so screen readers announce the new step.
        /// Set it only when the user just moved to a different step (e.g. after a successful Next or Previous),
        /// not on the first visit or when validation errors need attention.
        /// Default is <c>false</c>.
        /// </summary>
        public bool FocusActiveStep { get; set; }

        /// <summary>
        /// The HTML heading tag to be used (e.g., h1, h2, etc.) in the stepper's heading.
        /// Default is <see cref="HeadingTag.h2"/>.
        /// </summary>
        public HeadingTag HeadingTag { get; set; } = HeadingTag.h2;

        /// <summary>
        /// The main heading text to display in the stepper's heading.
        /// Defaults to the label of the active step, so heading navigation identifies where the user is in the process.
        /// </summary>
        public string? HeadingTitle { get; set; }

        /// <summary>
        /// Gets or sets the collection of steps for the process.
        /// </summary>
        public IEnumerable<StepperStep> Steps { get; set; } = new List<StepperStep>();

        /// <summary>
        /// Processes the tag helper and generates the HTML output for the stepper component.
        /// </summary>
        /// <param name="context">Contains information associated with the current HTML tag.</param>
        /// <param name="output">The output that will be rendered by the tag helper.</param>
        /// <exception cref="ArgumentNullException">Thrown when output is null.</exception>
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);

            output.TagName = "div";
            var html = new StringBuilder();

            // Position and total are counted over visible steps so hidden steps never produce "Step 4 of 3".
            var visibleSteps = Steps.Where(s => !s.IsHidden && !string.IsNullOrWhiteSpace(s.Label)).ToList();

            var activeStep = visibleSteps.FirstOrDefault(s => s.GetStatusByCurrentStep(CurrentStep) == StepperStepStatus.active);
            var headingTitle = !string.IsNullOrWhiteSpace(HeadingTitle) ? HeadingTitle : activeStep?.Label ?? Stepper.Title_Default;

            html.AppendLine(CultureInfo.InvariantCulture, $"<gcds-heading tag='{HeadingTag}'>{HtmlEncoder.Default.Encode(headingTitle)}</gcds-heading>");
            var focusAttribute = FocusActiveStep ? " data-fdcp-stepper-focus" : string.Empty;
            html.AppendLine(CultureInfo.InvariantCulture, $"<nav class='fdcp-stepper' aria-label='{HtmlEncoder.Default.Encode(Stepper.Progress_Label)}'{focusAttribute}>");
            html.AppendLine("<ol class='fdcp-stepper__list'>");

            for (var index = 0; index < visibleSteps.Count; index++)
            {
                var step = visibleSteps[index];
                var status = step.GetStatusByCurrentStep(CurrentStep);
                // The active step can receive focus from script without becoming a Tab stop.
                var currentAttribute = status == StepperStepStatus.active ? " aria-current='step' tabindex='-1'" : string.Empty;

                html.AppendLine(CultureInfo.InvariantCulture, $"<li class='fdcp-step {status}'{currentAttribute}>");

                // Circle. Decorative: the label conveys the position and status.
                html.AppendLine(CultureInfo.InvariantCulture, $"<div class='fdcp-step-circle' aria-hidden='true'>{step.GetDisplayHtml(CurrentStep)}</div>");

                // Label, with the position and status for screen readers (e.g. "Step 1 of 3: Intro, completed").
                // The active step has no status text because aria-current='step' already announces it.
                var position = string.Format(CultureInfo.CurrentCulture, Stepper.StepPosition, index + 1, visibleSteps.Count);
                var statusText = status == StepperStepStatus.completed ? Stepper.Status_Completed : Stepper.Status_Upcoming;
                var statusHtml = status == StepperStepStatus.active ? string.Empty : $"<span class='visibility-sr-only'>, {statusText}</span>";
                var labelContent = $"<span class='visibility-sr-only'>{position}</span> {HtmlEncoder.Default.Encode(step.Label)}{statusHtml}";
                string labelHtml;
                if (step.IsLink && !string.IsNullOrEmpty(step.LinkUrl))
                {
                    labelHtml = string.Format(
                        CultureInfo.InvariantCulture,
                        "<gcds-link href='{0}'>{1}</gcds-link>",
                        step.LinkUrl,
                        labelContent);
                }
                else
                {
                    labelHtml = labelContent;
                }
                html.AppendLine(CultureInfo.InvariantCulture, $"<div class='fdcp-step-label'>{labelHtml}</div>");

                // Status badge (if defined).
                if (!string.IsNullOrEmpty(step.StatusBadgeLabel))
                {
                    var badgeHtml = RenderStatusBadge(step);
                    if (!string.IsNullOrEmpty(badgeHtml))
                        html.AppendLine(badgeHtml);
                }

                html.AppendLine("</li>");
            }

            html.AppendLine("</ol>");
            html.AppendLine("</nav>");
            output.Content.SetHtmlContent(html.ToString());
        }

        /// <summary>
        /// Renders the status badge for a step by delegating to <see cref="FDCPBadgeTagHelper"/>.
        /// This ensures any changes to the badge tag helper are automatically reflected here.
        /// </summary>
        /// <param name="step">The step whose status badge should be rendered.</param>
        /// <returns>HTML string for the badge, or an empty string if rendering fails.</returns>
        private static string RenderStatusBadge(StepperStep step)
        {
            if (string.IsNullOrEmpty(step.StatusBadgeLabel))
                return string.Empty;

            var badgeHelper = new FDCPBadgeTagHelper
            {
                Style = step.StatusBadgeStyle,
                Inverted = step.StatusBadgeStyleInverted ?? false
            };

            var context = new TagHelperContext(
                tagName: "fdcp-badge",
                allAttributes: new TagHelperAttributeList(),
                items: new Dictionary<object, object?>(),
                uniqueId: string.Create(CultureInfo.InvariantCulture, $"fdcp-badge-{step.StepNumber}")
            );

            var childContent = new DefaultTagHelperContent();
            childContent.SetHtmlContent(step.StatusBadgeLabel);

            var output = new TagHelperOutput(
                "fdcp-badge",
                new TagHelperAttributeList(),
                (useCachedResult, encoder) =>
                {
                    return Task.FromResult<TagHelperContent>(childContent);
                })
            {
                TagMode = TagMode.StartTagAndEndTag
            };

            badgeHelper.ProcessAsync(context, output).GetAwaiter().GetResult();

            using var writer = new StringWriter(CultureInfo.InvariantCulture);
            output.WriteTo(writer, HtmlEncoder.Default);
            return writer.ToString();
        }
    }
}