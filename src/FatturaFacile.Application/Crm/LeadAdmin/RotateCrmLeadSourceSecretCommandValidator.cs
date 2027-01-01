// <copyright file="RotateCrmLeadSourceSecretCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="RotateCrmLeadSourceSecretCommand"/>.</summary>
public sealed class RotateCrmLeadSourceSecretCommandValidator : AbstractValidator<RotateCrmLeadSourceSecretCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RotateCrmLeadSourceSecretCommandValidator"/> class.</summary>
    public RotateCrmLeadSourceSecretCommandValidator()
    {
        _ = RuleFor(c => c.Rotate).Must(v => CrmChoices.Allows(v, "both", "webhook_secret", "api_key")).OverridePropertyName("rotate").WithMessage("The credential is not valid.");
    }
}
