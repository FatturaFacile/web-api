// <copyright file="HealthExpenseExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The exported data of a year. It is not the official Sistema TS file.</summary>
/// <param name="FormatStatus">The verification state of the format.</param>
/// <param name="Year">The payment year.</param>
/// <param name="Rows">The rows.</param>
public sealed record HealthExpenseExportDto(string FormatStatus, int Year, IReadOnlyList<HealthExpenseExportRow> Rows);
