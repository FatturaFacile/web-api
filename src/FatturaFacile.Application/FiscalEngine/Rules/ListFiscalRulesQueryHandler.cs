// <copyright file="ListFiscalRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Lists the rules by country, kind and code, the latest period first.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListFiscalRulesQueryHandler(IRepository<FiscalRule> rules, IGridQuery gridQuery)
    : IRequestHandler<ListFiscalRulesQuery, GridResult<FiscalRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<FiscalRuleDto>> Handle(ListFiscalRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FiscalRule> Filter(IQueryable<FiscalRule> query, ListFiscalRulesQuery request)
    {
        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country.ToUpperInvariant();
            query = query.Where(r => r.Country == country);
        }

        if (!string.IsNullOrEmpty(request.RuleType))
        {
            query = query.Where(r => r.RuleType == request.RuleType);
        }

        if (!string.IsNullOrEmpty(request.Code))
        {
            query = query.Where(r => r.Code == request.Code);
        }

        if (FiscalEngineFormats.Date(request.On) is { } on)
        {
            query = query.Where(r => r.ValidFrom <= on && (r.ValidTo == null || r.ValidTo >= on));
        }

        return query;
    }

    private async Task<GridResult<FiscalRuleDto>> HandleCoreAsync(ListFiscalRulesQuery request, CancellationToken cancellationToken)
    {
        var perPage = int.TryParse(request.PerPage, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size)
            ? size
            : ListFiscalRulesQuery.DefaultPerPage;
        var ordered = Filter(rules.Query(), request)
            .OrderBy(r => r.Country)
            .ThenBy(r => r.RuleType)
            .ThenBy(r => r.Code)
            .ThenByDescending(r => r.ValidFrom)
            .ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(
            ordered,
            FiscalRuleListing.Columns,
            request.Grid with { PerPage = perPage },
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(FiscalRuleDto.From);
    }
}
