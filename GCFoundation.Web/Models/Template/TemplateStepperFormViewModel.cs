using GCFoundation.Components.Enums;
using GCFoundation.Components.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GCFoundation.Web.Models.Template
{
    /// <summary>
    /// View model for the Stepper template demo form.
    /// </summary>
    public sealed class TemplateStepperFormViewModel : BaseViewModel
    {
        /// <summary>Number of the step introducing the form.</summary>
        public const int IntroStep = 1;

        /// <summary>Number of the step asking for the user's name.</summary>
        public const int InfoStep = 2;

        /// <summary>Number of the step asking for the user's province and contact options.</summary>
        public const int DetailsStep = 3;

        /// <summary>Number of the step showing the answers in disabled fields.</summary>
        public const int ReviewStep = 4;

        /// <summary>Number of the last step, listing the answers before they are submitted.</summary>
        public const int SubmitStep = 5;

        /// <summary>
        /// Gets the names of the fields that can be edited on a step, which are the only ones validated when that step is posted.
        /// </summary>
        /// <param name="step">The step number.</param>
        /// <returns>The editable field names of the step, or none if the step has no editable fields.</returns>
        public static IReadOnlyList<string> GetStepFields(int step) => step switch
        {
            InfoStep => [nameof(FirstName), nameof(LastName)],
            DetailsStep => [nameof(Province), nameof(ContactOptions)],
            _ => []
        };

        /// <summary>
        /// Gets or sets the selected contact options.
        /// </summary>
        [Display(Name = "Stepper_Demo_ContactOptions_Label", Description = "Stepper_Demo_ContactOptions_Hint", ResourceType = typeof(Resources.Template))]
        public IEnumerable<string>? ContactOptions { get; set; }

        /// <summary>
        /// Gets or sets the number of the step the user is on.
        /// </summary>
        public int CurrentStep { get; set; } = IntroStep;

        /// <summary>
        /// Gets or sets whether the user just moved to a different step, so focus moves to the active step.
        /// </summary>
        public bool StepChanged { get; set; }

        /// <summary>
        /// Gets or sets the user's first name.
        /// </summary>
        [Required]
        [Display(Name = "Stepper_Demo_FirstName_Label", Description = "Stepper_Demo_FirstName_Hint", ResourceType = typeof(Resources.Template))]
        public string? FirstName { get; set; }

        /// <summary>
        /// Gets or sets the user's last name.
        /// </summary>
        [Required]
        [Display(Name = "Stepper_Demo_LastName_Label", Description = "Stepper_Demo_LastName_Hint", ResourceType = typeof(Resources.Template))]
        public string? LastName { get; set; }

        /// <summary>
        /// Gets or sets the selected province or territory.
        /// </summary>
        [Display(Name = "Stepper_Demo_Province_Label", ResourceType = typeof(Resources.Template))]
        public string? Province { get; set; }

        /// <summary>
        /// Available options.
        /// </summary>
        public IEnumerable<SelectListItem> ContactOptionsList { get; set; } =
        [
            new() { Value = "email", Text = Resources.Template.Stepper_Demo_ContactOptions_Email },
            new() { Value = "sms", Text = Resources.Template.Stepper_Demo_ContactOptions_Sms }
        ];

        /// <summary>
        /// Available province options.
        /// </summary>
        public IEnumerable<SelectListItem> ProvinceList { get; set; } =
        [
            new() { Value = "AB", Text = Resources.Template.Stepper_Demo_Province_Alberta },
            new() { Value = "BC", Text = Resources.Template.Stepper_Demo_Province_BritishColumbia },
            new() { Value = "ON", Text = Resources.Template.Stepper_Demo_Province_Ontario },
            new() { Value = "QC", Text = Resources.Template.Stepper_Demo_Province_Quebec }
        ];

        /// <summary>
        /// Steps of the demo.
        /// </summary>
        public IReadOnlyList<StepperStep> Steps { get; } =
        [
            new() { StepNumber = IntroStep, Label = Resources.Template.Stepper_Demo_Step1_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = InfoStep, Label = Resources.Template.Stepper_Demo_Step2_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = DetailsStep, Label = Resources.Template.Stepper_Demo_Step3_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = ReviewStep, Label = Resources.Template.Stepper_Demo_Step4_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = SubmitStep, Label = Resources.Template.Stepper_Demo_Step5_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml }
        ];

        private const string CompletedIconHtml = "<i class='fa fa-check'></i>";
        private const string InProgressIconHtml = "<i class='fa fa-spinner'></i>";
    }
}