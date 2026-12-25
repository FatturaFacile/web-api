// <copyright file="DssRecordLinksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Where a record can be followed.</summary>
/// <param name="Source">The source document.</param>
/// <param name="ReportBuilder">The report builder.</param>
public sealed record DssRecordLinksDto(string Source, string ReportBuilder);
