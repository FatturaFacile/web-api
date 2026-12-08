// <copyright file="ListFiscalRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Lists the shared rules and the rules of the company.
/// </summary>
/// <param name="Grid">Paging, sorting and column filters.</param>
public sealed record ListFiscalRulesQuery(GridRequest Grid) : IQuery<GridResult<FiscalRuleDto>>
{
    /// <summary>The page size when "per_page" is not sent.</summary>
    public const int DefaultPerPage = 50;

    /// <summary>The largest page size.</summary>
    public const int MaxPerPage = 100;

    /// <summary>Gets the country filter.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the kind filter.</summary>
    public string? RuleType { get; init; }

    /// <summary>Gets the code filter.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the date the rules must be valid on ("yyyy-MM-dd").</summary>
    public string? On { get; init; }

    /// <summary>Gets the page size as sent.</summary>
    public string? PerPage { get; init; }
}
