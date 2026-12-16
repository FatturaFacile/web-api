// <copyright file="ClosePackingSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// One-click closure of the order: closes the open parcels, issues the delivery note for the packed quantities, builds the
/// packing list and moves the order and the wave on ("POST /api/v1/wms/packing/sessions/{id}/close").
/// </summary>
/// <param name="SessionId">The session.</param>
public sealed record ClosePackingSessionCommand(Guid SessionId) : ICommand<PackingCloseResultDto>, ITransactionalRequest
{
    /// <summary>Gets the format of the labels of the parcels closed now.</summary>
    public Optional<string?> LabelFormat { get; init; }
}
