// <copyright file="ListConditionRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="ListConditionRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="book">The rule book.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListConditionRulesQueryHandler(IRepository<QmcConditionRule> rules, ConditionRuleBook book, IGridQuery gridQuery)
    : IRequestHandler<ListConditionRulesQuery, GridResult<ConditionRuleDto>>
{
    private static readonly GridColumnMap<QmcConditionRule> Columns = new GridColumnMap<QmcConditionRule>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("parameter_code", x => x.ParameterCode)
        .Add("direction", x => x.Direction)
        .Add("is_active", x => x.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<ConditionRuleDto>> Handle(ListConditionRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QmcConditionRule> Matching(IQueryable<QmcConditionRule> query, string term) =>
        query.Where(x => x.Name.ToLower().Contains(term) || x.ParameterCode.ToLower().Contains(term));

    private async Task<GridResult<ConditionRuleDto>> HandleCoreAsync(ListConditionRulesQuery request, CancellationToken cancellationToken)
    {
        var query = rules.Query();
        if (request.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(x => x.IsActive == active);
        }

        if (request.Search is { } search)
        {
            query = Matching(query, search.Trim().ToLowerInvariant());
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(x => x.Name), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<QmcConditionRule> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
