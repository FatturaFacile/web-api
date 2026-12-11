// <copyright file="InstrumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// What an installment produces when it is emitted.
/// </summary>
public static class InstrumentTypes
{
    /// <summary>An advance invoice at once.</summary>
    public const string AdvanceInvoiceImmediate = "advance_invoice_immediate";

    /// <summary>A pro-forma advance request.</summary>
    public const string AdvanceProformaRequest = "advance_proforma_request";

    /// <summary>An earnest money receipt.</summary>
    public const string EarnestMoneyDeposit = "earnest_money_deposit";

    /// <summary>A security deposit receipt.</summary>
    public const string SecurityDeposit = "security_deposit";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [AdvanceInvoiceImmediate, AdvanceProformaRequest, EarnestMoneyDeposit, SecurityDeposit];

    /// <summary>Tells whether the instrument is a deposit receipt rather than an invoice.</summary>
    /// <param name="instrument">The instrument.</param>
    /// <returns>True for an earnest-money or security deposit.</returns>
    public static bool IsDeposit(string? instrument) =>
        string.Equals(instrument, EarnestMoneyDeposit, StringComparison.Ordinal)
        || string.Equals(instrument, SecurityDeposit, StringComparison.Ordinal);
}
