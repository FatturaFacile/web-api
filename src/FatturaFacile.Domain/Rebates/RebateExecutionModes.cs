// <copyright file="RebateExecutionModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The ways a supplier rebate settlement proposal is executed.
/// </summary>
public static class RebateExecutionModes
{
    /// <summary>The supplier is asked for a credit note: executing the proposal only records the request.</summary>
    public const string CreditNoteRequest = "credit_note_request";

    /// <summary>An active charge invoice is issued to the supplier.</summary>
    public const string ChargeInvoice = "charge_invoice";

    /// <summary>The amount is set off against an open payable of the supplier.</summary>
    public const string ApSetOff = "ap_set_off";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [CreditNoteRequest, ChargeInvoice, ApSetOff];
}
