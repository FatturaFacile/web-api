// <copyright file="MatchRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The rules of the engine, in order of strength.</summary>
public static class MatchRules
{
    /// <summary>The QR or creditor reference.</summary>
    public const string StructuredReference = "structured_reference";

    /// <summary>The exact amount with a recognised counterparty.</summary>
    public const string AmountCounterparty = "amount_counterparty";

    /// <summary>The invoice number in the remittance text.</summary>
    public const string FuzzyInvoice = "fuzzy_invoice";

    /// <summary>Gives the rank of a rule, lower is stronger.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The rank.</returns>
    public static int Rank(string rule) => rule switch
    {
        StructuredReference => 0,
        AmountCounterparty => 1,
        _ => 2,
    };
}
