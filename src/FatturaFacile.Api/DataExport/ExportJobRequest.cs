// <copyright file="ExportJobRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.DataExport;

/// <summary>The body of a request of an export.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
public sealed record ExportJobRequest(string? Dataset, string? From, string? To);
