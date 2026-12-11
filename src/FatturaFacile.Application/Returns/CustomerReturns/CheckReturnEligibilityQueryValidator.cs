// <copyright file="CheckReturnEligibilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Validates <see cref="CheckReturnEligibilityQuery"/> (Laravel "EligibilityCheckRequest").
/// </summary>
public sealed class CheckReturnEligibilityQueryValidator : AbstractValidator<CheckReturnEligibilityQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CheckReturnEligibilityQueryValidator"/> class.
    /// </summary>
    public CheckReturnEligibilityQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, query);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, CheckReturnEligibilityQuery query)
    {
        _ = ContractRules.Filled(failures, "contact_id", query.ContactId, Presence.Required);
        _ = ContractRules.Filled(failures, "invoice_id", query.InvoiceId, Presence.Optional);
        _ = ContractRules.Filled(failures, "delivery_note_id", query.DeliveryNoteId, Presence.Optional);
        ContractRules.Text(failures, "reason_code", query.ReasonCode, Presence.Required, ReturnReasonCode.CodeMaxLength);
        _ = ContractRules.Filled(failures, "requested_on", query.RequestedOn, Presence.Optional);
        ContractRules.Amount(failures, "restocking_fee_percent", query.RestockingFeePercent, Presence.Optional, 0m, 100m);
        ReturnLineRules.Lines(failures, query.Lines, detailed: false);
    }
}
