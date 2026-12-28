// <copyright file="ReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The reconciliation of the intercompany balances.</summary>
/// <param name="Pairs">The pairs.</param>
/// <param name="Summary">The counts.</param>
public sealed record ReconciliationDto(IReadOnlyList<ReconciliationPairDto> Pairs, ReconciliationSummaryDto Summary);
