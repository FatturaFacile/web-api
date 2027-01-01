// <copyright file="ConvertCrmLeadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Validates <see cref="ConvertCrmLeadCommand"/>.</summary>
public sealed class ConvertCrmLeadCommandValidator : AbstractValidator<ConvertCrmLeadCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConvertCrmLeadCommandValidator"/> class.</summary>
    public ConvertCrmLeadCommandValidator()
    {
        _ = RuleFor(c => c.NewAccountName).MaximumLength(200);
        _ = RuleFor(c => c.AccountTier).Must(v => v is null || CrmAccountTiers.All.Contains(v, StringComparer.Ordinal)).WithMessage("The tier is not valid.");
        _ = RuleFor(c => c.ContactRole).Must(v => v is null || CrmContactRoles.All.Contains(v, StringComparer.Ordinal)).WithMessage("The contact role is not valid.");
        _ = RuleFor(c => c.OpportunityName).MaximumLength(200);
        _ = RuleFor(c => c.OpportunityAmount).GreaterThanOrEqualTo(0m).When(c => c.OpportunityAmount is not null);
    }
}
