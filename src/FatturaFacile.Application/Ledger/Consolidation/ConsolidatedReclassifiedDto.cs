// <copyright file="ConsolidatedReclassifiedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The consolidated figures of a run laid out by a statement scheme (Laravel "ConsolidationRunController@reclassified").
/// </summary>
/// <param name="RunId">The run.</param>
/// <param name="SchemeId">The statement scheme.</param>
/// <param name="SchemeName">The name of the scheme.</param>
/// <param name="StatementType">The type of the scheme: income_statement or balance_sheet.</param>
/// <param name="From">The first day the amounts cover; the beginning for a balance sheet scheme.</param>
/// <param name="To">The last day.</param>
/// <param name="Currency">The group currency.</param>
/// <param name="Rows">The rows in the order of the scheme.</param>
public sealed record ConsolidatedReclassifiedDto(
    Guid RunId,
    Guid SchemeId,
    string SchemeName,
    string StatementType,
    string? From,
    string To,
    string Currency,
    IReadOnlyList<ReclassifiedRowDto> Rows);
