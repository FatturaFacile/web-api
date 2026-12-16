// <copyright file="PollVlmRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Reads the state of a request from the gateway and applies it ("POST /api/v1/wms/vlm/requests/{id}/poll"). A closed request is
/// returned unchanged.
/// </summary>
/// <param name="RequestId">The request.</param>
public sealed record PollVlmRequestCommand(Guid RequestId) : ICommand<VlmRequestDto>;
