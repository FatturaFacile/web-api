// <copyright file="CurrencyRevaluationLineTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>What a line of a revaluation values.</summary>
public static class CurrencyRevaluationLineTypes
{
    /// <summary>Open receivables of a control account.</summary>
    public const string Receivable = "receivable";

    /// <summary>Open payables of a control account.</summary>
    public const string Payable = "payable";

    /// <summary>A bank account.</summary>
    public const string Bank = "bank";

    /// <summary>A cash register.</summary>
    public const string Cash = "cash";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Receivable, Payable, Bank, Cash];
}
