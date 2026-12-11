// <copyright file="UpdateWarrantyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Validates <see cref="UpdateWarrantyCommand"/> (Laravel "WarrantyRequest" on PUT).
/// </summary>
public sealed class UpdateWarrantyCommandValidator : AbstractValidator<UpdateWarrantyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWarrantyCommandValidator"/> class.
    /// </summary>
    public UpdateWarrantyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "starts_on", command.StartsOn, Presence.RequiredWhenSent);
            _ = ContractRules.Filled(failures, "ends_on", command.EndsOn, Presence.RequiredWhenSent);
            ContractRules.OneOf(failures, "coverage_type", command.CoverageType, Presence.Optional, WarrantyCoverageTypes.All);
            ContractRules.Text(failures, "coverage_terms", command.CoverageTerms, Presence.Optional, Warranty.TextMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
