// <copyright file="CreditNoteRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The field rules of a credit note against an advance invoice (Laravel "AdvanceCreditNoteRequest").
/// </summary>
public static class CreditNoteRules
{
    /// <summary>Checks the credit note form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="credit">The form.</param>
    public static void Check(ICollection<ValidationFailure> failures, CreditNoteSpec credit)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(credit);
        ContractRules.OneOf(failures, "mode", credit.Mode, Presence.Required, CreditNoteModes.All);
        var byAmount = string.Equals(credit.Mode.Value, CreditNoteModes.Amount, StringComparison.Ordinal);
        var byLines = string.Equals(credit.Mode.Value, CreditNoteModes.Lines, StringComparison.Ordinal);
        ContractRules.Amount(failures, "amount", credit.Amount, byAmount ? Presence.Required : Presence.Optional, 0m, max: null, minExclusive: true);
        TwoDecimals(failures, "amount", credit.Amount);
        ContractRules.Text(failures, "reason", credit.Reason, Presence.Optional, CreditNoteSpec.ReasonMaxLength);
        _ = ContractRules.Filled(failures, "date", credit.Date, Presence.Optional);
        if (credit.Lines.Value is not { } lines)
        {
            if (byLines)
            {
                ContractRules.Add(failures, "lines", "The lines field is required when mode is lines.");
            }

            return;
        }

        if (lines.Count is 0 or > CreditNoteSpec.MaxLines)
        {
            ContractRules.Add(failures, "lines", lines.Count == 0 ? "The lines field must have at least 1 items." : $"The lines field must not have more than {CreditNoteSpec.MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Amount(failures, prefix + "vat_rate", lines[index].VatRate, Presence.Required, 0m, 100m);
            ContractRules.Amount(failures, prefix + "net", lines[index].Net, Presence.Required, 0m, max: null, minExclusive: true);
            TwoDecimals(failures, prefix + "net", lines[index].Net);
        }
    }

    private static void TwoDecimals(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value)
    {
        if (value.Value is { } number && decimal.Round(number, 2, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-2 decimal places.");
        }
    }
}
