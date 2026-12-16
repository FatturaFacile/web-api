// <copyright file="RemeasureLeaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Validates <see cref="RemeasureLeaseCommand"/>.</summary>
public sealed class RemeasureLeaseCommandValidator : AbstractValidator<RemeasureLeaseCommand>
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RemeasureLeaseCommandValidator"/> class.</summary>
    public RemeasureLeaseCommandValidator()
    {
        this.Check(Rules);
    }

    private static void Rules(RemeasureLeaseCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "effective_date", command.EffectiveDate, Presence.Required);
        ContractRules.OneOf(failures, "reason", command.Reason, Presence.Required, LeaseCatalog.RemeasurementReasons);
        var index = string.Equals(command.Reason.Value, LeaseCatalog.IndexChange, StringComparison.Ordinal);
        var revised = string.Equals(command.Reason.Value, LeaseCatalog.Modification, StringComparison.Ordinal)
            || string.Equals(command.Reason.Value, LeaseCatalog.Reassessment, StringComparison.Ordinal);
        if (index && command.NewPaymentAmount.Value is null)
        {
            ContractRules.Add(failures, "new_payment_amount", "The new payment amount field is required.");
        }

        if (revised && command.NewDiscountRatePercent.Value is null)
        {
            ContractRules.Add(failures, "new_discount_rate_percent", "The new discount rate percent field is required.");
        }

        ContractRules.Amount(failures, "new_payment_amount", command.NewPaymentAmount, Presence.Optional, 0m, MaxAmount, minExclusive: true);
        ContractRules.Amount(failures, "new_discount_rate_percent", command.NewDiscountRatePercent, Presence.Optional, 0m, 100m);
        ClmValidation.Whole(failures, "remaining_term_months", command.RemainingTermMonths, Presence.Optional, 1, LeaseCatalog.MaxTermMonths);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 4000);
    }
}
