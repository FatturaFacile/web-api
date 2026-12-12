// <copyright file="CreatePickingCartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Creates a picking cart and one scannable compartment per slot ("POST /api/v1/wms/picking/carts").
/// </summary>
public sealed record CreatePickingCartCommand : ICommand<PickingCartDto>, ITransactionalRequest, IPickingCartBody
{
    /// <summary>Gets the warehouse the cart belongs to.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <inheritdoc />
    public Optional<string?> Code { get; init; }

    /// <inheritdoc />
    public Optional<string?> Barcode { get; init; }

    /// <inheritdoc />
    public Optional<int?> SlotCount { get; init; }

    /// <inheritdoc />
    public Optional<string?> Status { get; init; }

    /// <inheritdoc />
    public Optional<string?> Notes { get; init; }
}
