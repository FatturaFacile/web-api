// <copyright file="ExportRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Designer;

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>What to export.</summary>
/// <param name="Plan">The checked definition.</param>
/// <param name="Name">The name of a saved report.</param>
/// <param name="ReportId">The saved report.</param>
/// <param name="Format">The format.</param>
/// <param name="Locale">The regional locale; <see langword="null"/> for keys and raw values.</param>
public sealed record ExportRequest(ReportPlan Plan, string? Name, Guid? ReportId, string Format, string? Locale);
