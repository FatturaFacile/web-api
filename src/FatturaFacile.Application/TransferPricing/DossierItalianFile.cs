// <copyright file="DossierItalianFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The Italian national documentation (Provv. AdE 23/11/2020).</summary>
/// <param name="EntityStructure">The entities.</param>
/// <param name="Transactions">The intercompany transactions.</param>
/// <param name="CostBaseReconciliation">The cost base reconciliation.</param>
/// <param name="PliBenchmarks">The indicators against their benchmarks.</param>
public sealed record DossierItalianFile(
    IReadOnlyList<DossierEntity> EntityStructure,
    IReadOnlyList<DossierTransaction> Transactions,
    IReadOnlyList<DossierReconciliation> CostBaseReconciliation,
    IReadOnlyList<DossierIndicator> PliBenchmarks);
