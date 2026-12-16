// <copyright file="ReceiveVlmCallbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// The callback of a lift gateway: it reports that a request is in progress, completed, failed or cancelled
/// ("POST /api/v1/wms/vlm/callbacks/{deviceId}", anonymous). The caller is identified by the HMAC-SHA256 signature of the raw body,
/// made with the callback secret of the lift; a request already closed is returned unchanged.
/// </summary>
/// <param name="DeviceId">The lift.</param>
/// <param name="Body">The raw body, as signed.</param>
/// <param name="Signature">The value of the "X-VLM-Signature" header, if any.</param>
public sealed record ReceiveVlmCallbackCommand(Guid DeviceId, string Body, string? Signature) : ICommand<VlmRequestDto>;
