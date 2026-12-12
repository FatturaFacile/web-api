// <copyright file="PaymentFlowRequestRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>The form rules of a payment file body (Laravel "PaymentFlowRequest").</summary>
public static class PaymentFlowRequestRules
{
    /// <summary>The most payments of a file.</summary>
    public const int MaxLines = 1000;

    private static readonly string[] CategoryPurposes = ["CASH", "CORT", "INTC", "PENS", "SALA", "SUPP", "TAXS", "TREA"];

    private static readonly string[] ChargeBearers = ["DEBT", "CRED", "SHAR", "SLEV"];

    /// <summary>Checks a body.</summary>
    /// <param name="request">The body.</param>
    /// <param name="today">Today.</param>
    /// <param name="failures">The failures.</param>
    public static void Check(IPaymentFlowRequest request, DateOnly today, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(failures);
        ContractRules.OneOf(failures, "flow", request.Flow, Presence.Required, [.. PaymentFlowDefinition.All.Select(f => f.Flow)]);
        _ = ContractRules.Filled(failures, "bank_account_id", request.BankAccountId, Presence.Required);
        _ = ContractRules.Filled(failures, "execution_date", request.ExecutionDate, Presence.Required);
        TreasuryRules.NotBefore(failures, "execution_date", request.ExecutionDate, today);
        if (request.Currency.Value is not null)
        {
            TreasuryRules.CurrencyCode(failures, "currency", request.Currency);
        }

        ContractRules.Text(failures, "cuc", request.Cuc, Presence.Optional, 8);
        ContractRules.OneOf(failures, "category_purpose", request.CategoryPurpose, Presence.Optional, CategoryPurposes);
        ContractRules.OneOf(failures, "charge_bearer", request.ChargeBearer, Presence.Optional, ChargeBearers);
        CheckLines(failures, request.Lines.Value);
    }

    private static void CheckLines(ICollection<ValidationFailure> failures, IReadOnlyList<PaymentFlowLineInput>? lines)
    {
        if (lines is null || lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count > MaxLines)
        {
            ContractRules.Add(failures, "lines", "The lines field must not have more than 1000 items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Text(failures, prefix + "recipient_name", new(line.RecipientName), Presence.Required, PaymentLine.RecipientNameMaxLength);
            ContractRules.Text(failures, prefix + "recipient_iban", new(line.RecipientIban), Presence.Required, 42);
            ContractRules.Text(failures, prefix + "recipient_bic", new(line.RecipientBic), Presence.Optional, 11);
            ContractRules.Amount(failures, prefix + "amount", new(line.Amount), Presence.Required, 0m, max: null, minExclusive: true);
            ContractRules.Text(failures, prefix + "remittance_reference", new(line.RemittanceReference), Presence.Optional, 200);
            ContractRules.Text(failures, prefix + "structured_creditor_ref", new(line.StructuredCreditorRef), Presence.Optional, 35);
            ContractRules.Text(failures, prefix + "end_to_end_id", new(line.EndToEndId), Presence.Optional, 35);
        }
    }
}
