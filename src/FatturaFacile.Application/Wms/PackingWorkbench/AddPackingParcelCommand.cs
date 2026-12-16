// <copyright file="AddPackingParcelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Adds the next parcel to a session, optionally with a packaging type ("POST /api/v1/wms/packing/sessions/{id}/parcels").
/// </summary>
/// <param name="SessionId">The session.</param>
public sealed record AddPackingParcelCommand(Guid SessionId) : ICommand<ShipmentParcelDto>, ITransactionalRequest
{
    /// <summary>Gets the packaging type.</summary>
    public Optional<string?> PackagingTypeCode { get; init; }
}
