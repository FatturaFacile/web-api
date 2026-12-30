// <copyright file="RunAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The result of the cost plus engine; nothing is stored yet.</summary>
/// <param name="Lines">The lines.</param>
/// <param name="TotalRaw">The collected costs in the run currency.</param>
/// <param name="Weights">The driver value of every agreement.</param>
public sealed record RunAllocation(IReadOnlyList<TransferPricingRunLine> Lines, decimal TotalRaw, IReadOnlyDictionary<Guid, decimal> Weights);
