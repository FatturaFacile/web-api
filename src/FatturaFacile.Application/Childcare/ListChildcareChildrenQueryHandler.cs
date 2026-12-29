// <copyright file="ListChildcareChildrenQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareChildrenQuery"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListChildcareChildrenQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareChildPresenter presenter,
    IGridQuery grid)
    : IRequestHandler<ListChildcareChildrenQuery, GridResult<ChildcareChildDto>>
{
    private static readonly GridColumnMap<ChildcareChild> Columns = new GridColumnMap<ChildcareChild>()
        .Add("reference_code", x => x.ReferenceCode)
        .Add("group_id", x => x.GroupId)
        .Add("status", x => x.Status)
        .Add("enrolled_on", x => x.EnrolledOn)
        .Add("left_on", x => x.LeftOn)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ChildcareChildDto>> Handle(ListChildcareChildrenQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ChildcareChildDto>> HandleCoreAsync(ListChildcareChildrenQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var status = string.IsNullOrWhiteSpace(request.Status) ? ChildcareChildStatuses.Active : request.Status;
        var source = children.Query().Where(c => c.Status == status);
        if (request.GroupId is { } groupId)
        {
            source = source.Where(c => c.GroupId == groupId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpperInvariant();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL: the reference codes are upper case ASCII.
            source = source.Where(c => c.ReferenceCode.ToUpper().Contains(search));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        var result = await grid.ExecuteAsync(source.OrderBy(c => c.ReferenceCode), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var records = (await presenter.PresentAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return result.Map(c => records[c.Id]);
    }
}
