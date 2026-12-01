using GCFoundation.Components.Enums;
using GCFoundation.Components.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GCFoundation.Web.Models.Template
{
    /// <summary>
    /// View model for the Stepper template demo form.
    /// </summary>
    public sealed class TemplateStepperFormViewModel : BaseViewModel
    {
        /// <summary>
        /// Gets or sets the selected contact options.
        /// </summary>
        [Display(Name = "Stepper_Demo_ContactOptions_Label", Description = "Stepper_Demo_ContactOptions_Hint", ResourceType = typeof(Resources.Template))]
        public IEnumerable<string>? ContactOptions { get; set; }

        /// <summary>
        /// Gets or sets the number of the step the user is on.
        /// </summary>
        public int CurrentStep { get; set; } = 1;

        /// <summary>
        /// Gets or sets whether the user just moved to a different step, so focus moves to the active step.
        /// </summary>
        [BindNever]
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
            new() { StepNumber = 1, Label = Resources.Template.Stepper_Demo_Step1_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = 2, Label = Resources.Template.Stepper_Demo_Step2_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = 3, Label = Resources.Template.Stepper_Demo_Step3_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = 4, Label = Resources.Template.Stepper_Demo_Step4_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml },
            new() { StepNumber = 5, Label = Resources.Template.Stepper_Demo_Step5_Label, DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = CompletedIconHtml, InProgressIconHtml = InProgressIconHtml }
        ];

        private const string CompletedIconHtml = "<i class='fa fa-check'></i>";
        private const string InProgressIconHtml = "<i class='fa fa-spinner'></i>";
    }
}