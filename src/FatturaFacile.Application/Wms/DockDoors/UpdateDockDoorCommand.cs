// <copyright file="UpdateDockDoorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Changes a dock door ("PUT /api/v1/wms/dock-doors/{id}"); a field that is not sent stays as it is. The warehouse never changes.
/// </summary>
/// <param name="DockDoorId">The door.</param>
public sealed record UpdateDockDoorCommand(Guid DockDoorId) : ICommand<DockDoorDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name; null clears it.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the direction.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets a value indicating whether the door is usable.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the notes; null clears them.</summary>
    public Optional<string?> Notes { get; init; }
}
