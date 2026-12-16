// <copyright file="LeaseMaturityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>Validates <see cref="LeaseMaturityQuery"/>.</summary>
public sealed class LeaseMaturityQueryValidator : AbstractValidator<LeaseMaturityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="LeaseMaturityQueryValidator"/> class.</summary>
    public LeaseMaturityQueryValidator()
    {
        this.Check(Rules);
    }

    private static void Rules(LeaseMaturityQuery query, ICollection<ValidationFailure> failures)
    {
        if (query.AsOf is not null && !DateOnly.TryParseExact(query.AsOf, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            ContractRules.Add(failures, "as_of", "The as of field must match the format Y-m-d.");
        }

        if (query.Currency is not null && !LeaseCatalog.Currencies.Contains(query.Currency, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, "currency", "The selected currency is invalid.");
        }
    }
}
