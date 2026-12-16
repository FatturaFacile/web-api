// <copyright file="VlmGatewayCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// A request to a lift as the transport sees it, vendor-neutral.
/// </summary>
/// <param name="Target">The gateway of the lift.</param>
/// <param name="CorrelationId">The id the gateway must quote back in its callback.</param>
/// <param name="RequestType">What the lift is asked to do, see WmsVlmRequestTypes.</param>
/// <param name="TrayCode">The tray.</param>
/// <param name="Bay">The bay.</param>
/// <param name="PositionCode">The position inside the tray, if any.</param>
/// <param name="Quantity">The quantity, if any.</param>
/// <param name="PayloadJson">What the gateway needs to know about the goods (SKU, lot), if any.</param>
/// <param name="ExternalReference">The reference the gateway gave, once the request was accepted.</param>
/// <param name="Status">The status of the request in the WMS.</param>
/// <param name="CallbackUrl">Where the gateway reports back.</param>
public sealed record VlmGatewayCall(
    VlmGatewayTarget Target,
    string CorrelationId,
    string RequestType,
    string TrayCode,
    int Bay,
    string? PositionCode,
    decimal? Quantity,
    string? PayloadJson,
    string? ExternalReference,
    string Status,
    string CallbackUrl);
