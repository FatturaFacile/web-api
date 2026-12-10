// <copyright file="GetInventoryBookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Builds the inventory book of a fiscal year.
/// </summary>
public sealed record GetInventoryBookQuery : IQuery<InventoryBookDto>, IInventoryBookRequest
{
    /// <inheritdoc/>
    public Optional<int?> Year { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Format { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> RequireClosed { get; init; }
}
