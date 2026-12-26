// <copyright file="OaiConnectionCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The check of one country.</summary>
/// <param name="Country">The country.</param>
/// <param name="Ok">Whether the call succeeded.</param>
/// <param name="LatencyMs">The latency.</param>
/// <param name="Configurations">The number of remote configurations.</param>
/// <param name="Message">The error of the service.</param>
/// <param name="Code">The stable error code.</param>
public sealed record OaiConnectionCheckDto(string Country, bool Ok, int? LatencyMs, int? Configurations, string? Message, string? Code);
