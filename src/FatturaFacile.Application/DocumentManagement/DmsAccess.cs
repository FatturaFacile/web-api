// <copyright file="DmsAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>
/// Who may do what in the document manager. Owners and administrators manage everything; the other roles see the documents
/// their role is allowed to, outside the folders their role is kept out of, and confidential ones only with a confidential role.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="documents">The documents.</param>
/// <param name="folders">The folders.</param>
public sealed class DmsAccess(
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenant,
    IRepository<DmsDocument> documents,
    IRepository<DmsFolder> folders)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin];
    private static readonly string[] ConfidentialRoles = ["accountant", "hr", "hr_manager"];

    private DmsViewer? _viewer;

    /// <summary>Loads who the current user is in the document manager.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The viewer.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public async Task<DmsViewer> ViewerAsync(CancellationToken cancellationToken)
    {
        if (_viewer is not null)
        {
            return _viewer;
        }

        var userId = currentUser.UserId ?? throw DmsErrors.Forbidden();
        var tenantId = tenant.TenantId ?? Guid.Empty;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var role = rows.FirstOrDefault(m => !m.IsSuspended)?.Role ?? string.Empty;
        var manager = ManagerRoles.Contains(role, StringComparer.Ordinal);
        _viewer = new DmsViewer(userId, role, manager, manager || ConfidentialRoles.Contains(role, StringComparer.Ordinal));
        return _viewer;
    }

    /// <summary>Requires the current user to be an owner or an administrator.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The viewer.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user is not a manager.</exception>
    public async Task<DmsViewer> RequireManagerAsync(CancellationToken cancellationToken)
    {
        var viewer = await ViewerAsync(cancellationToken).ConfigureAwait(false);
        return viewer.IsManager ? viewer : throw DmsErrors.Forbidden();
    }

    /// <summary>Lists the folders the role is kept out of, with every folder under them.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the folders.</returns>
    public async Task<IReadOnlyList<Guid>> DeniedFolderIdsAsync(string role, CancellationToken cancellationToken)
    {
        var rows = await folders.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var denied = rows
            .Where(f => DmsJson.ReadRoles(f.AccessRolesJson) is { Count: > 0 } allowed && !allowed.Contains(role, StringComparer.Ordinal))
            .Select(f => f.Id)
            .ToHashSet();
        int before;
        do
        {
            before = denied.Count;
            foreach (var child in rows.Where(f => f.ParentId is { } parent && denied.Contains(parent)))
            {
                _ = denied.Add(child.Id);
            }
        }
        while (denied.Count != before);
        return [.. denied];
    }

    /// <summary>Builds the query of the documents the viewer may see.</summary>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<IQueryable<DmsDocument>> VisibleDocumentsAsync(DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return VisibleDocumentsCoreAsync(viewer, cancellationToken);
    }

    /// <summary>Tells whether the viewer may see a document.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the document exists and is visible.</returns>
    public async Task<bool> CanSeeDocumentAsync(Guid documentId, DmsViewer viewer, CancellationToken cancellationToken)
    {
        var visible = await VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false);
        return visible.Any(d => d.Id == documentId);
    }

    private async Task<IQueryable<DmsDocument>> VisibleDocumentsCoreAsync(DmsViewer viewer, CancellationToken cancellationToken)
    {
        var query = documents.Query();
        if (viewer.IsManager)
        {
            return query;
        }

        if (!viewer.CanSeeConfidential)
        {
            query = query.Where(d => !d.IsConfidential);
        }

        var token = DmsJson.RoleToken(viewer.Role);
        query = query.Where(d => d.AccessRolesJson == DmsJson.EmptyList || d.AccessRolesJson.Contains(token));
        var denied = await DeniedFolderIdsAsync(viewer.Role, cancellationToken).ConfigureAwait(false);
        return denied.Count == 0 ? query : query.Where(d => d.FolderId == null || !denied.Contains(d.FolderId.Value));
    }
}
