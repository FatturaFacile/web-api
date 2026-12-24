// <copyright file="ListTaxSwissSchedulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ListTaxSwissSchedulesQuery"/>.</summary>
public sealed class ListTaxSwissSchedulesQueryValidator : AbstractValidator<ListTaxSwissSchedulesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTaxSwissSchedulesQueryValidator"/> class.</summary>
    public ListTaxSwissSchedulesQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            TaxPaymentChecks.OneOf(context, "authority_level", query.AuthorityLevel, TaxSwissAuthorityLevels.All);
            if (query.TaxYear is < 2000 or > 2100)
            {
                context.AddFailure("tax_year", "The tax year field must be between 2000 and 2100.");
            }

            if (query.CantonCode is { Length: not 2 })
            {
                context.AddFailure("canton_code", "The canton code field must be 2 characters.");
            }
        });
    }
}
