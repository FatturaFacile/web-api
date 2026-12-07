// <copyright file="ReclassifiedStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// A statement of a fiscal year laid out by a statement scheme (Laravel "FinancialAnalysisController@reclassified").
/// </summary>
/// <param name="SchemeId">The statement scheme.</param>
/// <param name="SchemeName">The name of the scheme.</param>
/// <param name="StatementType">The type of the scheme: income_statement or balance_sheet.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="From">The first day the amounts cover; the beginning for a balance sheet scheme.</param>
/// <param name="To">The last day.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="Rows">The rows in the order of the scheme.</param>
public sealed record ReclassifiedStatementDto(
    Guid SchemeId,
    string SchemeName,
    string StatementType,
    Guid FiscalYearId,
    string? From,
    string To,
    string Currency,
    IReadOnlyList<ReclassifiedRowDto> Rows);
