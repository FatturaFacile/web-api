// <copyright file="VlmDispatchResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The answer of a gateway to a request sent to a lift.
/// </summary>
/// <param name="Accepted">Whether the gateway accepted the request.</param>
/// <param name="ExternalReference">The reference the gateway gave to the request.</param>
/// <param name="Error">Why the gateway refused it.</param>
/// <param name="ResponseJson">The answer of the gateway, a JSON object, if any.</param>
public sealed record VlmDispatchResult(bool Accepted, string? ExternalReference, string? Error, string? ResponseJson);
