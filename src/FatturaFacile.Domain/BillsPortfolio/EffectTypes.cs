// <copyright file="EffectTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The instruments of the portfolio (Laravel "EffectType"): two kinds of bank cheque and three kinds of bill of exchange. Only the
/// payable bill is a liability of the company.
/// </summary>
public static class EffectTypes
{
    /// <summary>A bank cheque.</summary>
    public const string BankCheque = "ASSEGNO_BANCARIO";

    /// <summary>A banker's draft ("assegno circolare").</summary>
    public const string CashierCheque = "ASSEGNO_CIRCOLARE";

    /// <summary>A promissory note ("pagherò").</summary>
    public const string PromissoryNote = "PAGHERO";

    /// <summary>An accepted draft ("tratta accettata").</summary>
    public const string AcceptedDraft = "TRATTA_ACCETTATA";

    /// <summary>A bill the company issued to a supplier.</summary>
    public const string PayableBill = "CAMBIALE_PASSIVA";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [BankCheque, CashierCheque, PromissoryNote, AcceptedDraft, PayableBill];

    /// <summary>Gets the bills of exchange, which carry the proportional stamp duty.</summary>
    public static IReadOnlyList<string> Bills { get; } = [PromissoryNote, AcceptedDraft, PayableBill];

    /// <summary>Tells whether the instrument is a cheque.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a cheque.</returns>
    public static bool IsCheck(string type) => string.Equals(type, BankCheque, StringComparison.Ordinal) || string.Equals(type, CashierCheque, StringComparison.Ordinal);

    /// <summary>Tells whether the instrument carries the proportional stamp duty (the cheques do not).</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a bill of exchange.</returns>
    public static bool BearsStampDuty(string type) => !IsCheck(type);

    /// <summary>Gets the direction of an instrument.</summary>
    /// <param name="type">The type.</param>
    /// <returns>Payable for the payable bill, receivable otherwise.</returns>
    public static string DirectionOf(string type) => string.Equals(type, PayableBill, StringComparison.Ordinal) ? EffectDirections.Payable : EffectDirections.Receivable;
}
