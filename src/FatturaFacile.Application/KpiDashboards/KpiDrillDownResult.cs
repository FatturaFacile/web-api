// <copyright file="KpiDrillDownResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A drill-down, as a page or as a file.</summary>
/// <param name="Page">The records.</param>
/// <param name="Csv">The file when an export was asked.</param>
public sealed record KpiDrillDownResult(KpiDrillDownDto Page, ReadOnlyMemory<byte>? Csv);
