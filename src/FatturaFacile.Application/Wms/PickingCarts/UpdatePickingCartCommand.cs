// <copyright file="UpdatePickingCartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Changes a picking cart ("PUT /api/v1/wms/picking/carts/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="PickingCartId">The cart.</param>
public sealed record UpdatePickingCartCommand(Guid PickingCartId) : ICommand<PickingCartDto>, ITransactionalRequest, IPickingCartBody
{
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
