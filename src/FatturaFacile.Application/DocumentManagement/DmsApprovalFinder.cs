// <copyright file="DmsApprovalFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Finds the approval requests on documents the viewer may see.</summary>
/// <param name="requests">The approval requests.</param>
/// <param name="access">The access rules.</param>
public sealed class DmsApprovalFinder(IRepository<DmsApprovalRequest> requests, DmsAccess access)
{
    /// <summary>Finds a request whose document the viewer may see.</summary>
    /// <param name="id">The request.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The visible request.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The request does not exist or its document is not visible.</exception>
    public Task<DmsApprovalRequest> RequireVisibleAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return RequireVisibleCoreAsync(id, viewer, cancellationToken);
    }

    private async Task<DmsApprovalRequest> RequireVisibleCoreAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        var approval = await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DmsErrors.ApprovalRequestNotFound();
        return await access.CanSeeDocumentAsync(approval.DocumentId, viewer, cancellationToken).ConfigureAwait(false)
            ? approval
            : throw DmsErrors.ApprovalRequestNotFound();
    }
}
