// <copyright file="DimensionReportRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The result of one cost center, profit center or project.
/// </summary>
/// <param name="DimensionId">The cost center, profit center or project.</param>
/// <param name="Code">The code; <see langword="null"/> for a project, which has no code here.</param>
/// <param name="Name">The name; <see langword="null"/> for a project, which has no name here.</param>
/// <param name="Revenue">The revenue with four decimals.</param>
/// <param name="Expenses">The cost of goods sold and the expenses with four decimals.</param>
/// <param name="NetResult">The revenue less the expenses, with four decimals.</param>
public sealed record DimensionReportRowDto(Guid DimensionId, string? Code, string? Name, string Revenue, string Expenses, string NetResult);
