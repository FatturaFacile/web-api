// <copyright file="SddMandateAmendment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Applies an amendment to a mandate and reports what changed, keyed by the column names.</summary>
public static class SddMandateAmendment
{
    /// <summary>Applies the new data.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="command">The new data.</param>
    /// <returns>The changes; empty when nothing differs.</returns>
    public static IReadOnlyDictionary<string, object?> Apply(SddMandate mandate, AmendSddMandateCommand command)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        ArgumentNullException.ThrowIfNull(command);
        var changes = new Dictionary<string, object?>(StringComparer.Ordinal);
        ApplyIban(mandate, command.DebtorIban.Value, changes);
        ApplyReference(mandate, command.MandateReference.Value, changes);
        if (command.DebtorBic.Value is { } bic && !string.Equals(bic, mandate.DebtorBic, StringComparison.OrdinalIgnoreCase))
        {
            mandate.DebtorBic = bic.ToUpperInvariant();
            changes["debtor_bic"] = mandate.DebtorBic;
        }

        if (command.DebtorName.Value?.Trim() is { } name && !string.Equals(name, mandate.DebtorName, StringComparison.Ordinal))
        {
            mandate.DebtorName = name;
            changes["debtor_name"] = name;
        }

        if (command.NoticeDays.Value is { } days && days != mandate.NoticeDays)
        {
            mandate.NoticeDays = days;
            changes["notice_days"] = days;
        }

        return changes;
    }

    private static void ApplyIban(SddMandate mandate, string? value, Dictionary<string, object?> changes)
    {
        if (value is null)
        {
            return;
        }

        var iban = IbanValidator.Normalize(value);
        if (!IbanValidator.IsValid(iban))
        {
            throw SddMandateErrors.IbanInvalid();
        }

        if (!string.Equals(iban, mandate.DebtorIban, StringComparison.Ordinal))
        {
            mandate.PreviousDebtorIban = mandate.DebtorIban;
            mandate.DebtorIban = iban;
            changes["previous_debtor_iban"] = mandate.PreviousDebtorIban;
            changes["debtor_iban"] = iban;
        }
    }

    private static void ApplyReference(SddMandate mandate, string? value, Dictionary<string, object?> changes)
    {
        var reference = value?.Trim().ToUpperInvariant();
        if (reference is null || string.Equals(reference, mandate.MandateReference, StringComparison.Ordinal))
        {
            return;
        }

        mandate.PreviousMandateReference = mandate.MandateReference;
        mandate.MandateReference = reference;
        changes["previous_mandate_reference"] = mandate.PreviousMandateReference;
        changes["mandate_reference"] = reference;
    }
}
