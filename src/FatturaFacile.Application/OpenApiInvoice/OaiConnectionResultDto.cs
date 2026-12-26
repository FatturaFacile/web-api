// <copyright file="OaiConnectionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The outcome of the diagnostics.</summary>
/// <param name="Status">The connection status.</param>
/// <param name="LatencyMs">The mean latency.</param>
/// <param name="Message">The error of the service, or the code.</param>
/// <param name="Checks">The check of each enabled country.</param>
public sealed record OaiConnectionResultDto(string Status, int? LatencyMs, string Message, IReadOnlyList<OaiConnectionCheckDto> Checks);
