// <copyright file="ListControlPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="ListControlPlansQuery"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListControlPlansQueryHandler(ControlPlanBook book, IRepository<QualityControlPlan> plans, IGridQuery gridQuery) : IRequestHandler<ListControlPlansQuery, GridResult<ControlPlanDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ControlPlanDto>> Handle(ListControlPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private static IQueryable<QualityControlPlan> Matching(IQueryable<QualityControlPlan> query, string needle) =>
        query.Where(x => x.Code.ToLower().Contains(needle) || x.Name.ToLower().Contains(needle));

    private async Task<GridResult<ControlPlanDto>> HandleCoreAsync(ListControlPlansQuery request, CancellationToken cancellationToken)
    {
        var query = plans.Query();
        if (request.Stage is { } stage)
        {
            query = query.Where(x => x.TriggerStage == stage);
        }

        if (request.ProductId is { } productId)
        {
            query = query.Where(x => x.ProductId == productId);
        }

        if (request.ProductCategoryId is { } categoryId)
        {
            query = query.Where(x => x.ProductCategoryId == categoryId);
        }

        if (request.Active is { } active)
        {
            query = query.Where(x => x.IsActive == active);
        }

        if (request.Search is { } search)
        {
            query = Matching(query, search.ToLowerInvariant());
        }

        var ordered = query.OrderBy(x => x.Code).ThenByDescending(x => x.Version);
        var result = await gridQuery.ExecuteAsync(ordered, ControlPlanListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var views = await book.DescribeAsync(result.Page?.Items.ToArray() ?? [], cancellationToken).ConfigureAwait(false);
        return result.Map(x => views[x.Id]);
    }
}
