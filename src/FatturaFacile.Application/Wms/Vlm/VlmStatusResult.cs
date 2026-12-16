// <copyright file="VlmStatusResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The state of a request as the gateway reports it, already worded as a status of the WMS.
/// </summary>
/// <param name="Status">The status, see WmsVlmRequestStatuses.</param>
/// <param name="Quantity">The quantity the operator handled at the bay, if the gateway tells.</param>
/// <param name="Error">Why the request failed, if it did.</param>
/// <param name="ResponseJson">The answer of the gateway, a JSON object, if any.</param>
public sealed record VlmStatusResult(string Status, decimal? Quantity, string? Error, string? ResponseJson);
