// <copyright file="LinkTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The document a link of the chain records.
/// </summary>
public static class LinkTypes
{
    /// <summary>An advance invoice.</summary>
    public const string AdvanceInvoiceTd02 = "advance_invoice_td02";

    /// <summary>A pro-forma advance request.</summary>
    public const string ProformaAdvanceRequest = "proforma_advance_request";

    /// <summary>An earnest money receipt.</summary>
    public const string EarnestMoneyDeposit = "earnest_money_deposit";

    /// <summary>A security deposit receipt.</summary>
    public const string SecurityDeposit = "security_deposit";

    /// <summary>A credit note of an advance.</summary>
    public const string CreditNoteTd04 = "credit_note_td04";

    /// <summary>The final settlement invoice.</summary>
    public const string FinalSettlementTd01 = "final_settlement_td01";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [AdvanceInvoiceTd02, ProformaAdvanceRequest, EarnestMoneyDeposit, SecurityDeposit, CreditNoteTd04, FinalSettlementTd01];
}
