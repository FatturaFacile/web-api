// <copyright file="ListApprovalRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListApprovalRequestsQuery"/>.</summary>
/// <param name="requests">The approval requests.</param>
/// <param name="steps">The steps of the templates.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListApprovalRequestsQueryHandler(
    IRepository<DmsApprovalRequest> requests,
    IRepository<DmsApprovalTemplateStep> steps,
    DmsAccess access,
    DmsApprovalPresenter presenter,
    IGridQuery gridQuery)
    : IRequestHandler<ListApprovalRequestsQuery, GridResult<DmsApprovalRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DmsApprovalRequestDto>> Handle(ListApprovalRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsTrue(string? flag) =>
        string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase);

    private async Task<GridResult<DmsApprovalRequestDto>> HandleCoreAsync(ListApprovalRequestsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var visible = (await access.VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false)).Select(d => d.Id);
        var query = requests.Query().Where(r => visible.Contains(r.DocumentId));
        if (request.Status is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        if (request.DocumentId is { } documentId)
        {
            query = query.Where(r => r.DocumentId == documentId);
        }

        if (IsTrue(request.AwaitingMe))
        {
            var userId = viewer.UserId;
            var role = viewer.Role;
            var deciding = steps.Query().Where(s => (s.ApproverType == DmsApproverTypes.User && s.ApproverUserId == userId)
                || (s.ApproverType == DmsApproverTypes.Role && s.ApproverRole == role));
            query = query
                .Where(r => r.Status == DmsApprovalStatuses.Pending && (r.RequestedBy == null || r.RequestedBy != userId))
                .Where(r => deciding.Any(s => s.TemplateId == r.TemplateId && s.Position == r.CurrentStep));
        }

        var ordered = query.OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, DmsListing.ApprovalRequests, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(row => new DmsApprovalRequestDto { Id = row.Id });
        }

        var presented = (await presenter.PresentAsync(page.Items, withDecisions: false, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(row => presented[row.Id]);
    }
}
