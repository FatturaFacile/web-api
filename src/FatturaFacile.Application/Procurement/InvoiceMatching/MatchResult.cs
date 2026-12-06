// <copyright file="MatchResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The outcome of the evaluation of an invoice (Laravel "MatchResult"); nothing is stored yet.
/// </summary>
/// <param name="Type">The kind of matching (see <see cref="InvoiceMatchTypes"/>).</param>
/// <param name="Status">The outcome (see <see cref="InvoiceMatchStatuses"/>).</param>
/// <param name="Lines">The lines compared.</param>
/// <param name="Reasons">The distinct discrepancy reasons.</param>
/// <param name="Figures">The totals.</param>
/// <param name="Tolerances">The tolerances that were applied.</param>
public sealed record MatchResult(
    string Type,
    string Status,
    IReadOnlyList<MatchLineResult> Lines,
    IReadOnlyList<string> Reasons,
    InvoiceMatchFigures Figures,
    IReadOnlyList<MatchTolerance> Tolerances);
