// <copyright file="IncomeStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The consolidated income statement.</summary>
/// <param name="Rows">The rows.</param>
/// <param name="NetIncome">The result.</param>
/// <param name="NetIncomeNci">The part of the minority interests.</param>
/// <param name="NetIncomeGroup">The part of the group.</param>
public sealed record IncomeStatementDto(IReadOnlyList<StatementRowDto> Rows, string NetIncome, string NetIncomeNci, string NetIncomeGroup);
