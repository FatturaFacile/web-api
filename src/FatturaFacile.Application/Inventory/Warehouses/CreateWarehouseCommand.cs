// <copyright file="CreateWarehouseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Creates a warehouse (the legacy "WarehouseController::store").
/// </summary>
public sealed record CreateWarehouseCommand : ICommand<WarehouseDetailDto>, ITransactionalRequest, IWarehouseFields
{
    /// <inheritdoc/>
    public Optional<string?> Code { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Type { get; init; }

    /// <inheritdoc/>
    public Optional<string?> WarehouseType { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PickingStrategy { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsVirtual { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> OwnerContactId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Address { get; init; }

    /// <inheritdoc/>
    public Optional<string?> City { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PostalCode { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Country { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> ManagerUserId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> LegalOwnerType { get; init; }
}
