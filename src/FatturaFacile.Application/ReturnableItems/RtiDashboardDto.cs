// <copyright file="RtiDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The figures of the module.</summary>
/// <param name="UnitsByStatus">The units by status.</param>
/// <param name="UnitsTotal">The units total.</param>
/// <param name="QuantityOut">The quantity out.</param>
/// <param name="OverdueQuantity">The overdue quantity.</param>
/// <param name="Counterparties">The counterparties.</param>
/// <param name="AccruedUnbilled">The accrued unbilled.</param>
/// <param name="DraftBillings">The draft billings.</param>
/// <param name="ApprovedBillings">The approved billings.</param>
/// <param name="PendingPickups">The pending pickups.</param>
/// <param name="ScheduledPickups">The scheduled pickups.</param>
/// <param name="TopHolders">The top holders.</param>
public sealed record RtiDashboardDto(
    IReadOnlyDictionary<string, int> UnitsByStatus,
    int UnitsTotal,
    decimal QuantityOut,
    decimal OverdueQuantity,
    int Counterparties,
    IReadOnlyDictionary<string, decimal> AccruedUnbilled,
    int DraftBillings,
    int ApprovedBillings,
    int PendingPickups,
    int ScheduledPickups,
    IReadOnlyList<RtiTopHolderDto> TopHolders);
