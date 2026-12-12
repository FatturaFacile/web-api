// <copyright file="GetScadenzarioQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>Validates <see cref="GetScadenzarioQuery"/>: at most 400 days.</summary>
public sealed class GetScadenzarioQueryValidator : AbstractValidator<GetScadenzarioQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetScadenzarioQueryValidator"/> class.</summary>
    /// <param name="calendar">The calendar of the tenant.</param>
    public GetScadenzarioQueryValidator(ITenantCalendar calendar)
    {
        _ = RuleFor(c => c).CustomAsync(async (query, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            foreach (var (field, value) in new[] { ("from", query.From), ("to", query.To) })
            {
                if (value is not null && !IsoDate.TryParse(value, out _))
                {
                    ContractRules.Add(failures, field, $"The {field} field must match the format Y-m-d.");
                }
            }

            if (query.Sources.Any(s => !ScadenzarioSources.All.Contains(s, StringComparer.Ordinal)))
            {
                ContractRules.Add(failures, "sources", "The selected sources is invalid.");
            }

            if (failures.Count == 0)
            {
                var (from, to) = ScadenzarioPeriod.Of(query, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
                if (to < from)
                {
                    ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
                }
                else if (to.DayNumber - from.DayNumber > ScadenzarioPeriod.MaxDays)
                {
                    ContractRules.Add(failures, "to", "The period is at most 400 days.");
                }
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
