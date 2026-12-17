// <copyright file="CostingReportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>A generated file.</summary>
/// <param name="FileName">The name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The bytes.</param>
public sealed record CostingReportFile(
    string FileName,
    string ContentType,
    ReadOnlyMemory<byte> Content);
