// <copyright file="CancelVlmRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Withdraws an open request at the gateway and closes it here ("POST /api/v1/wms/vlm/requests/{id}/cancel").
/// </summary>
/// <param name="RequestId">The request.</param>
public sealed record CancelVlmRequestCommand(Guid RequestId) : ICommand<VlmRequestDto>;
