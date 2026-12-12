// <copyright file="ReleasePickWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Releases a picking wave: one pick list per sales order, all staged in the same bin.
/// </summary>
public sealed record ReleasePickWaveCommand : ICommand<PickWaveDto>, ITransactionalRequest
{
    /// <summary>Gets the warehouse (required).</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the staging or shipping bin of the warehouse (required).</summary>
    public Optional<Guid?> StagingBinId { get; init; }

    /// <summary>Gets the sales orders (required, 1 to 200).</summary>
    public Optional<IReadOnlyList<string>?> SalesOrderIds { get; init; }

    /// <summary>Gets the picker the lists are assigned to.</summary>
    public Optional<Guid?> AssignedPickerUserId { get; init; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
