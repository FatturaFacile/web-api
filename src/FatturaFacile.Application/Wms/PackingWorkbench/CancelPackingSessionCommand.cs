// <copyright file="CancelPackingSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Cancels an open packing session and discards its parcels ("POST /api/v1/wms/packing/sessions/{id}/cancel").
/// </summary>
/// <param name="SessionId">The session.</param>
public sealed record CancelPackingSessionCommand(Guid SessionId) : ICommand<PackingSessionDto>, ITransactionalRequest;
