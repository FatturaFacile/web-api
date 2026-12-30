// <copyright file="PreviewOmniTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="PreviewOmniTemplateQuery"/>.</summary>
public sealed class PreviewOmniTemplateQueryValidator : AbstractValidator<PreviewOmniTemplateQuery>
{
    private const int MaxButtons = 3;

    /// <summary>Initializes a new instance of the <see cref="PreviewOmniTemplateQueryValidator"/> class.</summary>
    public PreviewOmniTemplateQueryValidator()
    {
        _ = RuleFor(q => q.BodyText).NotEmpty().When(q => q.TemplateId is null).OverridePropertyName("body_text");
        _ = RuleFor(q => q.BodyText).MaximumLength(1024).OverridePropertyName("body_text");
        _ = RuleFor(q => q.InteractiveButtons)
            .Must(b => b is null || (b.Count <= MaxButtons && b.All(IsValid)))
            .OverridePropertyName("interactive_buttons")
            .WithMessage("The buttons are not valid.");
        _ = RuleFor(q => q.Variables)
            .Must(v => v?.Values.All(x => (x?.Length ?? 0) <= 300) != false)
            .OverridePropertyName("variables")
            .WithMessage("A value must not be longer than 300 characters.");
    }

    private static bool IsValid(OmniButton button) =>
        button is { Id.Length: > 0 and <= 64, Label.Length: > 0 and <= 25 }
        && (string.Equals(button.Type, "quick_reply", StringComparison.Ordinal) || string.Equals(button.Type, "url", StringComparison.Ordinal))
        && (button.Url?.Length ?? 0) <= 500;
}
