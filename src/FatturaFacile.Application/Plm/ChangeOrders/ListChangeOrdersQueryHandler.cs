// <copyright file="ListChangeOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Lists the change orders.</summary>
/// <param name="orders">The orders.</param>
/// <param name="approvals">The approval steps.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The user.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListChangeOrdersQueryHandler(
    IRepository<ChangeOrder> orders,
    IRepository<ChangeApproval> approvals,
    ChangeOrderReader reader,
    ICurrentUserService currentUser,
    IGridQuery gridQuery)
    : IRequestHandler<ListChangeOrdersQuery, GridResult<ChangeOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ChangeOrderDto>> Handle(ListChangeOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<ChangeOrder> Search(IQueryable<ChangeOrder> query, string term) =>
        query.Where(o => o.Code.ToLower().Contains(term) || o.Title.ToLower().Contains(term));

    private IQueryable<ChangeOrder> AwaitingUser(IQueryable<ChangeOrder> query)
    {
        var userId = currentUser.UserId ?? Guid.Empty;
        var pending = approvals.Query().Where(a => a.Department == null && a.Status == ChangeOrderVocabulary.StepPending);
        return query.Where(o => o.Status == ChangeOrderVocabulary.InReview
            && pending.Any(a => a.ChangeOrderId == o.Id && a.ApproverId == userId
                && !pending.Any(e => e.ChangeOrderId == o.Id && e.Sequence < a.Sequence)));
    }

    private async Task<GridResult<ChangeOrderDto>> HandleCoreAsync(ListChangeOrdersQuery request, CancellationToken cancellationToken)
    {
        var selection = orders.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(o => o.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Priority))
        {
            selection = selection.Where(o => o.Priority == request.Priority);
        }

        if (!string.IsNullOrEmpty(request.ChangeType))
        {
            selection = selection.Where(o => o.ChangeType == request.ChangeType);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            selection = Search(selection, request.Search.Trim().ToLowerInvariant());
        }

        if (string.Equals(request.AwaitingMe, "1", StringComparison.Ordinal) || string.Equals(request.AwaitingMe, "true", StringComparison.Ordinal))
        {
            selection = AwaitingUser(selection);
        }

        var ordered = selection.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ChangeOrderListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new ChangeOrderDto());
        }

        var described = await reader.DescribeAllAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var byId = described.ToDictionary(d => d.Id);
        return result.Map(o => byId[o.Id]);
    }
}
