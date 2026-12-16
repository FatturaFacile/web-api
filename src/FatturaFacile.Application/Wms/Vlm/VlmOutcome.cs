// <copyright file="VlmOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// What happened to a request: the new status with what the gateway told.
/// </summary>
/// <param name="Status">The new status.</param>
/// <param name="Quantity">The quantity the operator handled at the bay, if told.</param>
/// <param name="Error">What went wrong, if told.</param>
/// <param name="ResponseJson">The answer or callback of the gateway, if any.</param>
/// <param name="GatewayFailed">Whether the failure comes from sending the request, so the lift is marked in error.</param>
public sealed record VlmOutcome(string Status, decimal? Quantity, string? Error, string? ResponseJson, bool GatewayFailed);
