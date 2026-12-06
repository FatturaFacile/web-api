// <copyright file="FxRevaluationSides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The sides of an exchange revaluation of open items.
/// </summary>
public static class FxRevaluationSides
{
    /// <summary>
    /// The open receivables (customer items).
    /// </summary>
    public const string Receivable = "receivable";

    /// <summary>
    /// The open payables (supplier items).
    /// </summary>
    public const string Payable = "payable";

    /// <summary>
    /// The maximum length of the side column.
    /// </summary>
    public const int MaxLength = 20;
}
