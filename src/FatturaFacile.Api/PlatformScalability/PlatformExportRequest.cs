// <copyright file="PlatformExportRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.PlatformScalability;

/// <summary>The body of an export request.</summary>
/// <param name="Resource">The dataset.</param>
/// <param name="Format">csv, json, ndjson or xml.</param>
/// <param name="Search">The free text.</param>
/// <param name="Filter">The equality filters.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record PlatformExportRequest(string? Resource, string? Format, string? Search, IReadOnlyDictionary<string, string>? Filter, DateOnly? From, DateOnly? To);
