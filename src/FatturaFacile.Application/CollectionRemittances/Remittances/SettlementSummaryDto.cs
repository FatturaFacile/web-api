// <copyright file="SettlementSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>What a maturity settlement did.</summary>
/// <param name="Batches">The remittances touched.</param>
/// <param name="Items">The receivables collected.</param>
/// <param name="Amount">Their total.</param>
public sealed record SettlementSummaryDto(int Batches, int Items, decimal Amount);
