// <copyright file="MrpReleaseResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>The documents a release created.</summary>
/// <param name="PurchaseRequisitionIds">The requisitions.</param>
/// <param name="ProductionOrderIds">The production orders.</param>
public sealed record MrpReleaseResult(IReadOnlyList<Guid> PurchaseRequisitionIds, IReadOnlyList<Guid> ProductionOrderIds);
