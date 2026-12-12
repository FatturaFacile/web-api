// <copyright file="CreatePackingListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Packs what a pick list picked ("POST /api/v1/inventory/pick-lists/{id}/packing-list"): without instructions each item fills its own
/// cartons and the cartons their pallets, following the item master; "packages" describes a mixed packing instead.
/// </summary>
/// <param name="PickListId">The pick list.</param>
public sealed record CreatePackingListCommand(Guid PickListId) : ICommand<PackingListDto>, ITransactionalRequest
{
    /// <summary>Gets the delivery note the packing list belongs to, if any.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>Gets the packages of a mixed packing, or nothing to pack by the item master.</summary>
    public Optional<IReadOnlyList<PackingPackageInput>?> Packages { get; init; }
}
