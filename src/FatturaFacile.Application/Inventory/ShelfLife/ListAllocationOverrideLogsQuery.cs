// <copyright file="ListAllocationOverrideLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Lists the overrides of the FEFO sequence and of the minimum residual shelf lives, the latest first, with the grid protocol (the legacy
/// "ShelfLifeController::overrideLogs").
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListAllocationOverrideLogsQuery(GridRequest Grid) : IQuery<GridResult<AllocationOverrideLogDto>>
{
    /// <summary>
    /// Gets the first day to keep (from the start of the day).
    /// </summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>
    /// Gets the last day to keep (to the end of the day).
    /// </summary>
    public Optional<DateOnly?> To { get; init; }

    /// <summary>
    /// Gets the item to keep.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the reason code to keep.
    /// </summary>
    public Optional<string?> OverrideReasonCode { get; init; }

    /// <summary>
    /// Gets the violation type to keep.
    /// </summary>
    public Optional<string?> ViolationType { get; init; }

    /// <summary>
    /// Gets the authorising user to keep.
    /// </summary>
    public Optional<Guid?> AuthorizedByUserId { get; init; }

    /// <summary>
    /// Gets the sales order to keep.
    /// </summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>
    /// Gets the pick list to keep.
    /// </summary>
    public Optional<Guid?> PickListId { get; init; }
}
