using GCFoundation.Components.Enums;
using GCFoundation.Components.Models;
using GCFoundation.Components.TagHelpers.FDCP;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Globalization;

namespace GCFoundation.Tests.Components.Tests.TagHelpers.FDCP
{
    public class FDCPStepperTagHelperTests
    {
        private readonly TagHelperContext _context;
        private readonly TagHelperOutput _output;

        public FDCPStepperTagHelperTests()
        {
            _context = new TagHelperContext(
                new TagHelperAttributeList(),
                new Dictionary<object, object>(),
                "test-id");

            _output = new TagHelperOutput("fdcp-stepper",
                new TagHelperAttributeList(),
                (result, encoder) =>
                {
                    var tagHelperContent = new DefaultTagHelperContent();
                    return Task.FromResult<TagHelperContent>(tagHelperContent);
                });
        }

        [Fact]
        public void Process_WithDefaultValues_RendersCorrectly()
        {
            // Arrange
            var tagHelper = new FDCPStepperTagHelper();

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            Assert.Equal("div", _output.TagName);
            var content = _output.Content.GetContent();
            Assert.Contains("<gcds-heading tag='h2'>Current step</gcds-heading>", content);
            Assert.Contains("<nav class='fdcp-stepper' aria-label='Progress'>", content);
            Assert.Contains("<ol class='fdcp-stepper__list'>", content);
            Assert.Contains("</ol>", content);
            Assert.Contains("</nav>", content);
        }

        [Fact]
        public void Process_WithSteps_RendersAllSteps()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Step 1" },
                new StepperStep { StepNumber = 2, Label = "Step 2" },
                new StepperStep { StepNumber = 3, Label = "Step 3" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("class='fdcp-step completed'", content);
            Assert.Contains("class='fdcp-step active'", content);
            Assert.Contains("class='fdcp-step incomplete'", content);
            Assert.Contains("<div class='fdcp-step-label'><span class='visibility-sr-only'>Step 1 of 3:</span> Step 1<span class='visibility-sr-only'>, completed</span></div>", content);
            Assert.Contains("<div class='fdcp-step-label'><span class='visibility-sr-only'>Step 2 of 3:</span> Step 2</div>", content);
            Assert.Contains("<div class='fdcp-step-label'><span class='visibility-sr-only'>Step 3 of 3:</span> Step 3<span class='visibility-sr-only'>, upcoming</span></div>", content);
        }

        [Fact]
        public void Process_WithNullOutput_ThrowsArgumentNullException()
        {
            // Arrange
            var tagHelper = new FDCPStepperTagHelper();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => tagHelper.Process(_context, null!));
        }

        [Theory]
        [InlineData(1, "active", "incomplete", "incomplete")]
        [InlineData(2, "completed", "active", "incomplete")]
        [InlineData(3, "completed", "completed", "active")]
        public void Process_CorrectlyAssignsStepClasses(int currentStep, string step1Class, string step2Class, string step3Class)
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Step 1" },
                new StepperStep { StepNumber = 2, Label = "Step 2" },
                new StepperStep { StepNumber = 3, Label = "Step 3" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = currentStep,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains($"class='fdcp-step {step1Class}'", content);
            Assert.Contains($"class='fdcp-step {step2Class}'", content);
            Assert.Contains($"class='fdcp-step {step3Class}'", content);
        }

        [Fact]
        public void Process_WithHiddenStep_DoesNotRenderHiddenStep()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Intro" },
                new StepperStep { StepNumber = 2, Label = "Info", IsHidden = true },
                new StepperStep { StepNumber = 3, Label = "Details" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("Intro", content);
            Assert.DoesNotContain("Info", content);
            Assert.Contains("Details", content);
        }

        [Fact]
        public void Process_WithHiddenStep_CountsPositionOverVisibleSteps()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Intro" },
                new StepperStep { StepNumber = 2, Label = "Info", IsHidden = true },
                new StepperStep { StepNumber = 3, Label = "Details" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 3,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<span class='visibility-sr-only'>Step 1 of 2:</span> Intro", content);
            Assert.Contains("<span class='visibility-sr-only'>Step 2 of 2:</span> Details", content);
        }

        [Fact]
        public void Process_WithSteps_RendersEachStepAsListItem()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Step 1" },
                new StepperStep { StepNumber = 2, Label = "Step 2" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Equal(2, CountOccurrences(content, "<li class='fdcp-step "));
            Assert.Equal(2, CountOccurrences(content, "</li>"));
        }

        [Fact]
        public void Process_WithSteps_RendersStepPositionForScreenReaders()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Intro" },
                new StepperStep { StepNumber = 2, Label = "Info" },
                new StepperStep { StepNumber = 3, Label = "Details" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<span class='visibility-sr-only'>Step 1 of 3:</span> Intro", content);
            Assert.Contains("<span class='visibility-sr-only'>Step 2 of 3:</span> Info", content);
            Assert.Contains("<span class='visibility-sr-only'>Step 3 of 3:</span> Details", content);
        }

        [Fact]
        public void Process_WithFrenchCulture_RendersLocalizedProgressSemantics()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Intro" },
                new StepperStep { StepNumber = 2, Label = "Info" },
                new StepperStep { StepNumber = 3, Label = "Détails" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            using (new CultureScope("fr-CA"))
            {
                tagHelper.Process(_context, _output);
            }

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<nav class='fdcp-stepper' aria-label='Progression'>", content);
            Assert.Contains("<span class='visibility-sr-only'>Étape 1 sur 3 :</span> Intro", content);
            Assert.Contains("<span class='visibility-sr-only'>Étape 2 sur 3 :</span> Info", content);
            Assert.Contains("<span class='visibility-sr-only'>Étape 3 sur 3 :</span> D&#xE9;tails", content);
            Assert.Contains("Intro<span class='visibility-sr-only'>, terminée</span>", content);
            Assert.Contains("Info</div>", content);
            Assert.Contains("D&#xE9;tails<span class='visibility-sr-only'>, à venir</span>", content);
        }

        [Fact]
        public void Process_MarksOnlyActiveStepWithAriaCurrent()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Step 1" },
                new StepperStep { StepNumber = 2, Label = "Step 2" },
                new StepperStep { StepNumber = 3, Label = "Step 3" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<li class='fdcp-step active' aria-current='step' tabindex='-1'>", content);
            Assert.Equal(1, CountOccurrences(content, "aria-current="));
        }

        [Fact]
        public void Process_MakesOnlyActiveStepFocusableWithoutAddingATabStop()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Step 1" },
                new StepperStep { StepNumber = 2, Label = "Step 2" },
                new StepperStep { StepNumber = 3, Label = "Step 3" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Equal(1, CountOccurrences(content, "tabindex="));
            Assert.DoesNotContain("tabindex='0'", content);
        }

        [Fact]
        public void Process_ByDefault_DoesNotRequestFocusOnActiveStep()
        {
            // Arrange
            var tagHelper = new FDCPStepperTagHelper
            {
                Steps = [new StepperStep { StepNumber = 1, Label = "Step 1" }]
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            Assert.DoesNotContain("data-fdcp-stepper-focus", _output.Content.GetContent());
        }

        [Fact]
        public void Process_WithFocusActiveStep_RequestsFocusOnActiveStep()
        {
            // Arrange
            var tagHelper = new FDCPStepperTagHelper
            {
                FocusActiveStep = true,
                Steps = [new StepperStep { StepNumber = 1, Label = "Step 1" }]
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            Assert.Contains("<nav class='fdcp-stepper' aria-label='Progress' data-fdcp-stepper-focus>", _output.Content.GetContent());
        }

        [Fact]
        public void Process_WithIcons_HidesStepCircleFromAssistiveTechnologies()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Step 1", DisplayMode = StepperStepDisplayMode.Icon, CompletedIconHtml = "<i class='fa fa-check'></i>" },
                new StepperStep { StepNumber = 2, Label = "Step 2", DisplayMode = StepperStepDisplayMode.Icon, InProgressIconHtml = "<i class='fa fa-spinner'></i>" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<div class='fdcp-step-circle' aria-hidden='true'><i class='fa fa-check'></i></div>", content);
            Assert.Contains("<div class='fdcp-step-circle' aria-hidden='true'><i class='fa fa-spinner'></i></div>", content);
        }

        [Fact]
        public void Process_WithStepLink_RendersLinkCorrectly()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { 
                    StepNumber = 1, 
                    Label = "Step 1",
                    IsLink = true,
                    LinkUrl = "/step1"
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<gcds-link href='/step1'><span class='visibility-sr-only'>Step 1 of 1:</span> Step 1</gcds-link>", content);
        }

        [Fact]
        public void Process_WithCustomHeading_RendersHeadingCorrectly()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep {
                    StepNumber = 1,
                    Label = "Step 1",
                    IsLink = true,
                    LinkUrl = "/step1"
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                HeadingTag = GCFoundation.Components.Enums.HeadingTag.h3,
                HeadingTitle = "Custom title",
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<gcds-heading tag='h3'>Custom title</gcds-heading>", content);
        }

        [Fact]
        public void Process_WithoutHeadingTitle_UsesActiveStepLabelAsHeading()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep { StepNumber = 1, Label = "Intro" },
                new StepperStep { StepNumber = 2, Label = "Info" },
                new StepperStep { StepNumber = 3, Label = "Details" }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 2,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            Assert.Contains("<gcds-heading tag='h2'>Info</gcds-heading>", _output.Content.GetContent());
        }

        [Fact]
        public void Process_WithoutHeadingTitleOrActiveStep_UsesDefaultHeading()
        {
            // Arrange
            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 5,
                Steps = [new StepperStep { StepNumber = 1, Label = "Intro" }]
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            Assert.Contains("<gcds-heading tag='h2'>Current step</gcds-heading>", _output.Content.GetContent());
        }

        [Fact]
        public void Process_WithHtmlInLabelAndHeading_EncodesThem()
        {
            // Arrange
            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                HeadingTitle = "<b>Title</b>",
                Steps = [new StepperStep { StepNumber = 1, Label = "<script>alert(1)</script>" }]
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<gcds-heading tag='h2'>&lt;b&gt;Title&lt;/b&gt;</gcds-heading>", content);
            Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", content);
            Assert.DoesNotContain("<script>", content);
        }

        [Fact]
        public void Process_WithNullStatusBadgeLabel_DoesNotRenderBadge()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep
                {
                    StepNumber = 1,
                    Label = "Step 1",
                    StatusBadgeLabel = null
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.DoesNotContain("fdcp-badge", content);
        }

        [Fact]
        public void Process_WithEmptyStatusBadgeLabel_DoesNotRenderBadge()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep
                {
                    StepNumber = 1,
                    Label = "Step 1",
                    StatusBadgeLabel = ""
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.DoesNotContain("fdcp-badge", content);
        }

        [Fact]
        public void Process_WithStatusBadgeLabel_RendersBadgeWithDefaultStyle()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep
                {
                    StepNumber = 1,
                    Label = "Step 1",
                    StatusBadgeLabel = "New"
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("fdcp-badge", content);
            Assert.Contains("fdcp-badge-primary", content);
            Assert.Contains("<span class='fdcp-badge-content'>New</span>", content);
        }

        [Fact]
        public void Process_WithStatusBadgeLabelHtml_RendersHtmlInBadgeContent()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep
                {
                    StepNumber = 1,
                    Label = "Step 1",
                    StatusBadgeLabel = "<strong>New</strong> <em>today</em>"
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("<span class='fdcp-badge-content'><strong>New</strong> <em>today</em></span>", content);
            Assert.DoesNotContain("&lt;strong&gt;", content);
            Assert.DoesNotContain("&lt;em&gt;", content);
        }

        [Fact]
        public void Process_WithStatusBadgeStyle_RendersBadgeWithSpecifiedStyle()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep
                {
                    StepNumber = 1,
                    Label = "Step 1",
                    StatusBadgeLabel = "Complete",
                    StatusBadgeStyle = BadgeStyle.success
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("fdcp-badge-success", content);
            Assert.Contains("<span class='fdcp-badge-content'>Complete</span>", content);
        }

        [Fact]
        public void Process_WithStatusBadgeStyleInvertedTrue_RendersInvertedBadge()
        {
            // Arrange
            var steps = new[]
            {
                new StepperStep
                {
                    StepNumber = 1,
                    Label = "Step 1",
                    StatusBadgeLabel = "In review",
                    StatusBadgeStyle = BadgeStyle.primary,
                    StatusBadgeStyleInverted = true
                }
            };

            var tagHelper = new FDCPStepperTagHelper
            {
                CurrentStep = 1,
                Steps = steps
            };

            // Act
            tagHelper.Process(_context, _output);

            // Assert
            var content = _output.Content.GetContent();
            Assert.Contains("fdcp-badge-primary", content);
            Assert.Contains("inverted", content);
            Assert.Contains("<span class='fdcp-badge-content'>In review</span>", content);
        }

        private static int CountOccurrences(string content, string value)
        {
            var count = 0;
            var index = 0;
            while ((index = content.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += value.Length;
            }

            return count;
        }

        private sealed class CultureScope : IDisposable
        {
            private readonly CultureInfo previousCulture;
            private readonly CultureInfo previousUiCulture;

            public CultureScope(string cultureName)
            {
                previousCulture = CultureInfo.CurrentCulture;
                previousUiCulture = CultureInfo.CurrentUICulture;
                var culture = CultureInfo.GetCultureInfo(cultureName);
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
            }

            public void Dispose()
            {
                CultureInfo.CurrentCulture = previousCulture;
                CultureInfo.CurrentUICulture = previousUiCulture;
            }
        }
    }
}