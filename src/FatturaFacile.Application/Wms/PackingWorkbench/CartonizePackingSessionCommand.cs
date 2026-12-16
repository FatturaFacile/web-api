// <copyright file="CartonizePackingSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Automatic cartonization of what is left to pack: by default a preview of the proposed parcels, with apply set the parcels
/// are opened with that content ("POST /api/v1/wms/packing/sessions/{id}/cartonize").
/// </summary>
/// <param name="SessionId">The session.</param>
public sealed record CartonizePackingSessionCommand(Guid SessionId) : ICommand<CartonizeResultDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether the parcels are created.</summary>
    public Optional<bool?> Apply { get; init; }

    /// <summary>Gets a value indicating whether the content of the open parcels is packed again.</summary>
    public Optional<bool?> ReplaceOpen { get; init; }

    /// <summary>Gets the carton types the proposal is restricted to.</summary>
    public Optional<IReadOnlyList<string>?> CartonCodes { get; init; }
}
