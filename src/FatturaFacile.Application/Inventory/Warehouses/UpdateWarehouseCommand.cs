// <copyright file="UpdateWarehouseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Changes a warehouse (the legacy "WarehouseController::update"); a field that is not sent stays as it is.
/// </summary>
/// <param name="Id">The warehouse.</param>
public sealed record UpdateWarehouseCommand(Guid Id) : ICommand<WarehouseDetailDto>, ITransactionalRequest, IWarehouseFields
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
