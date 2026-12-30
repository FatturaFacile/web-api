// <copyright file="ProbeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The outcome of one probe.</summary>
/// <param name="Ok">Whether the answer was the expected one.</param>
/// <param name="HttpStatus">The HTTP status, when there was an answer.</param>
/// <param name="LatencyMs">The latency in milliseconds.</param>
/// <param name="TlsDaysRemaining">The days until the certificate expires.</param>
/// <param name="TlsValid">Whether the certificate is valid.</param>
/// <param name="Error">The failure.</param>
public sealed record ProbeResult(bool Ok, int? HttpStatus, int? LatencyMs, int? TlsDaysRemaining = null, bool? TlsValid = null, string? Error = null);
