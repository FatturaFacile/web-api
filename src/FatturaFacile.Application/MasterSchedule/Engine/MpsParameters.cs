// <copyright file="MpsParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>The lot sizing and stock parameters of an item.</summary>
/// <param name="Policy">The lot sizing policy.</param>
/// <param name="InitialOnHand">The opening stock.</param>
/// <param name="SafetyStock">The safety stock.</param>
/// <param name="FixedQty">The fixed or economic order quantity of the policy.</param>
/// <param name="CoverBuckets">The buckets covered by a period order.</param>
/// <param name="Minimum">The minimum order quantity.</param>
/// <param name="Multiple">The order multiple.</param>
public sealed record MpsParameters(string Policy, decimal InitialOnHand, decimal SafetyStock, decimal FixedQty = 0m, int CoverBuckets = 1, decimal Minimum = 0m, decimal Multiple = 0m);
