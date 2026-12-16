// <copyright file="RetryVlmRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Sends a failed request to the gateway again ("POST /api/v1/wms/vlm/requests/{id}/retry").
/// </summary>
/// <param name="RequestId">The request.</param>
public sealed record RetryVlmRequestCommand(Guid RequestId) : ICommand<VlmRequestDto>;
