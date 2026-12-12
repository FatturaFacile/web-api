// <copyright file="CreateDockDoorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Creates a dock door ("POST /api/v1/wms/dock-doors").
/// </summary>
public sealed record CreateDockDoorCommand : ICommand<DockDoorDto>, ITransactionalRequest
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the code, unique in the warehouse.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the direction; "both" when not sent.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets a value indicating whether the door is usable; true when not sent.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
