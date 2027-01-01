// <copyright file="RtiDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The figures of the module.</summary>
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
