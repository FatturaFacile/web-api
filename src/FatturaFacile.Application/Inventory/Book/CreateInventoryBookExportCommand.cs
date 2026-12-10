// <copyright file="CreateInventoryBookExportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Stores an immutable, checksummed export of the inventory book for audit retrieval. It needs the "inventory.book.export"
/// permission.
/// </summary>
public sealed record CreateInventoryBookExportCommand : ICommand<InventoryBookExportDto>, ITransactionalRequest, IInventoryBookRequest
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
