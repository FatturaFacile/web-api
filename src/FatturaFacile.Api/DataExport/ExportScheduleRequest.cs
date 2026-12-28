// <copyright file="ExportScheduleRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.DataExport;

/// <summary>The body of a recurring export.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="Period">The period.</param>
/// <param name="IsActive">Whether it runs.</param>
public sealed record ExportScheduleRequest(string? Dataset, string? Frequency, string? Period, bool? IsActive);
