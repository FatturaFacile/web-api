// <copyright file="CreateOmniTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="CreateOmniTemplateCommand"/>.</summary>
public sealed class CreateOmniTemplateCommandValidator : OmniTemplateValidator<CreateOmniTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOmniTemplateCommandValidator"/> class.</summary>
    public CreateOmniTemplateCommandValidator()
        : base(c => c.Input)
    {
        _ = RuleFor(c => c.Input.AccountId).NotEmpty().OverridePropertyName("account_id");
        _ = RuleFor(c => c.Input.TemplateCode).NotEmpty().OverridePropertyName("template_code");
        _ = RuleFor(c => c.Input.Category).NotEmpty().OverridePropertyName("category");
        _ = RuleFor(c => c.Input.LocaleCode).NotEmpty().OverridePropertyName("locale_code");
        _ = RuleFor(c => c.Input.BodyText).NotEmpty().OverridePropertyName("body_text");
    }
}
