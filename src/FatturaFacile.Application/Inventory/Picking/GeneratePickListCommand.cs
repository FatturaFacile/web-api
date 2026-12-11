// <copyright file="GeneratePickListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Generates a pick list.
/// </summary>
public sealed record GeneratePickListCommand : ICommand<StockPickListDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse to pick from.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the picker the list is assigned to.
    /// </summary>
    public Optional<Guid?> AssignedPickerUserId { get; init; }

    /// <summary>
    /// Gets the type of the document the list is for.
    /// </summary>
    public Optional<string?> OriginDocumentType { get; init; }

    /// <summary>
    /// Gets the document the list is for.
    /// </summary>
    public Optional<Guid?> OriginDocumentId { get; init; }

    /// <summary>
    /// Gets the requests.
    /// </summary>
    public Optional<IReadOnlyList<PickRequestInput>?> Items { get; init; }
}
