// <copyright file="ItalianVatLipeReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The reconciliation of the settlements of a communication with the ledger.
/// </summary>
/// <param name="Status">Balanced or unbalanced.</param>
/// <param name="Rows">One row per settlement.</param>
/// <param name="TotalExpected">The total of the settlements.</param>
/// <param name="TotalLedger">The total on the ledger.</param>
/// <param name="TotalDifference">Expected minus ledger.</param>
public sealed record ItalianVatLipeReconciliation(
    string Status,
    IReadOnlyList<ItalianVatLipeReconciliationRow> Rows,
    string TotalExpected,
    string TotalLedger,
    string TotalDifference);
