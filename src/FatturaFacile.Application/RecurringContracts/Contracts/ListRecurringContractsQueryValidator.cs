// <copyright file="ListRecurringContractsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Validates <see cref="ListRecurringContractsQuery"/>: the date, the number and the UUID filters must be well formed.
/// </summary>
public sealed class ListRecurringContractsQueryValidator : AbstractValidator<ListRecurringContractsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRecurringContractsQueryValidator"/> class.
    /// </summary>
    public ListRecurringContractsQueryValidator()
    {
        _ = RuleFor(q => q.Filter).Custom((filter, context) =>
        {
            var failures = new List<ValidationFailure>();
            if (!string.IsNullOrWhiteSpace(filter.CustomerId) && !Guid.TryParse(filter.CustomerId, out _))
            {
                ContractRules.Add(failures, "customer_id", "The customer id field must be a valid UUID.");
            }

            if (!string.IsNullOrWhiteSpace(filter.DueBefore) && !DateOnly.TryParseExact(filter.DueBefore, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "due_before", "The due before field must be a valid date.");
            }

            if (!string.IsNullOrWhiteSpace(filter.RenewingWithinDays) && !int.TryParse(filter.RenewingWithinDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                ContractRules.Add(failures, "renewing_within_days", "The renewing within days field must be an integer.");
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
