// <copyright file="VlmGatewayTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The gateway of one lift as the transport sees it: where it is, who makes it and how to authenticate. The token is in clear
/// here, for the call only; it is never logged or stored by the transport.
/// </summary>
/// <param name="DeviceId">The lift.</param>
/// <param name="Vendor">The maker, see WmsVlmVendors.</param>
/// <param name="EndpointUrl">The gateway endpoint, if any.</param>
/// <param name="AuthToken">The gateway token, if any.</param>
/// <param name="SettingsJson">The gateway overrides of the device, a JSON object, if any.</param>
public sealed record VlmGatewayTarget(Guid DeviceId, string Vendor, string? EndpointUrl, string? AuthToken, string? SettingsJson);
