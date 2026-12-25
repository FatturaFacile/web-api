// <copyright file="ProposeIntercompanyNettingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="ProposeIntercompanyNettingCommand"/>.
/// </summary>
public sealed class ProposeIntercompanyNettingCommandValidator : AbstractValidator<ProposeIntercompanyNettingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProposeIntercompanyNettingCommandValidator"/> class.
    /// </summary>
    public ProposeIntercompanyNettingCommandValidator()
    {
        _ = RuleFor(c => c.EntityATenantId)
            .NotNull().WithMessage("The entity a tenant id field is required.")
            .OverridePropertyName("entity_a_tenant_id");
        _ = RuleFor(c => c.EntityBTenantId)
            .NotNull().WithMessage("The entity b tenant id field is required.")
            .OverridePropertyName("entity_b_tenant_id");
        _ = RuleFor(c => c.AsOfDate)
            .NotNull().WithMessage("The as of date field is required.")
            .OverridePropertyName("as_of_date");
        _ = RuleFor(c => c.Currency)
            .Must(v => v is null || (v.Length == 3 && v.All(char.IsAsciiLetter))).WithMessage("The currency field must be 3 letters.")
            .OverridePropertyName("currency");
    }
}
