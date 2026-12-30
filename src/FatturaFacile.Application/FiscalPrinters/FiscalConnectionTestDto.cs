// <copyright file="FiscalConnectionTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The result of a connection test.</summary>
/// <param name="Reachable">Whether the device answered.</param>
/// <param name="LatencyMs">The latency, for network devices.</param>
/// <param name="Transport">"simulated", "network" or "bridge".</param>
/// <param name="Message">The reason, or "ok".</param>
public sealed record FiscalConnectionTestDto(bool Reachable, int? LatencyMs, string Transport, string Message);
