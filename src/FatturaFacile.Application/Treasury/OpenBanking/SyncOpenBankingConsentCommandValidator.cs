// <copyright file="SyncOpenBankingConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Validates <see cref="SyncOpenBankingConsentCommand"/>: the period ends today at the latest.</summary>
public sealed class SyncOpenBankingConsentCommandValidator : AbstractValidator<SyncOpenBankingConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncOpenBankingConsentCommandValidator"/> class.</summary>
    /// <param name="calendar">The calendar of the tenant.</param>
    public SyncOpenBankingConsentCommandValidator(ITenantCalendar calendar)
    {
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var failures = new List<ValidationFailure>();
            if (command.From.Value > today)
            {
                ContractRules.Add(failures, "from", "The from field must be a date before or equal to today.");
            }

            if (command.To.Value > today)
            {
                ContractRules.Add(failures, "to", "The to field must be a date before or equal to today.");
            }
            else if (command.To.Value < command.From.Value)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
