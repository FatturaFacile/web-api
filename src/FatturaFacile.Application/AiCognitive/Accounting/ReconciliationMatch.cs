// <copyright file="ReconciliationMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// The invoices a bank movement most likely pays.
/// </summary>
/// <param name="InvoiceIds">The invoices; more than one for a grouped payment.</param>
/// <param name="Type">"exact", "partial" or "grouped".</param>
/// <param name="Score">The confidence from 0 to 1.</param>
/// <param name="Open">The open amount of the invoices.</param>
/// <param name="Signals">The score of every signal that led to the match.</param>
/// <param name="Reasoning">The explanation for the reviewer.</param>
public sealed record ReconciliationMatch(IReadOnlyList<Guid> InvoiceIds, string Type, decimal Score, decimal Open, IReadOnlyDictionary<string, decimal> Signals, string Reasoning)
{
    /// <summary>The match of one invoice whose open amount equals the payment.</summary>
    public const string Exact = "exact";

    /// <summary>The match of one invoice that the payment does not cover.</summary>
    public const string Partial = "partial";

    /// <summary>The match of two or three invoices of one customer whose open amounts add up to the payment.</summary>
    public const string Grouped = "grouped";

    /// <summary>Gets the first invoice of the match.</summary>
    public Guid InvoiceId => InvoiceIds[0];
}
