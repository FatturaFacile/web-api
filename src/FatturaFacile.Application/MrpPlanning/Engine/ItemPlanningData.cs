// <copyright file="ItemPlanningData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The planning data of one item.</summary>
/// <param name="Id">The item.</param>
/// <param name="Code">The item code.</param>
/// <param name="Procurement">make, buy or subcontract.</param>
/// <param name="LeadTimeDays">The lead time.</param>
/// <param name="SafetyStock">The stock floor.</param>
/// <param name="OnHand">The stock on hand.</param>
/// <param name="Allocated">The reserved stock.</param>
/// <param name="ScrapPercentage">The scrap.</param>
/// <param name="LotRule">The lot sizing rule.</param>
/// <param name="MinimumLot">The minimum lot.</param>
/// <param name="Multiple">The lot multiple.</param>
/// <param name="EconomicQuantity">The economic order quantity.</param>
/// <param name="FixedDays">The days covered by one order.</param>
/// <param name="SupplierKey">The supplier calendar key.</param>
/// <param name="SupplierCountry">The supplier country.</param>
/// <param name="CustomsDays">The customs days of the item.</param>
/// <param name="BomId">The effective bill of materials.</param>
/// <param name="Components">The components.</param>
/// <param name="Operations">The routing operations.</param>
public sealed record ItemPlanningData(
    Guid Id,
    string Code,
    string Procurement,
    int LeadTimeDays,
    decimal SafetyStock,
    decimal OnHand,
    decimal Allocated,
    decimal ScrapPercentage,
    string LotRule,
    decimal MinimumLot,
    decimal Multiple,
    decimal EconomicQuantity,
    int FixedDays,
    string? SupplierKey,
    string? SupplierCountry,
    int? CustomsDays,
    Guid? BomId,
    IReadOnlyList<MrpBomLine> Components,
    IReadOnlyList<RoutingStep> Operations);
