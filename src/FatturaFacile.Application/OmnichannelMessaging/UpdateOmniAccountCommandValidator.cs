// <copyright file="UpdateOmniAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="UpdateOmniAccountCommand"/>.</summary>
public sealed class UpdateOmniAccountCommandValidator : OmniAccountValidator<UpdateOmniAccountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOmniAccountCommandValidator"/> class.</summary>
    public UpdateOmniAccountCommandValidator()
        : base(c => c.Input)
    {
        _ = RuleFor(c => c.Input.DisplayName).NotEmpty().MaximumLength(160).When(c => c.Input.Has(nameof(OmniAccountInput.DisplayName))).OverridePropertyName("display_name");
    }
}
