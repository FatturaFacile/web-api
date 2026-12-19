// <copyright file="ListFoldersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListFoldersQuery"/>: owners and administrators see every folder, the other roles the folders their role is not kept out of.</summary>
/// <param name="folders">The folders.</param>
/// <param name="access">Who may do what.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFoldersQueryHandler(IRepository<DmsFolder> folders, DmsAccess access, IMapper mapper)
    : IRequestHandler<ListFoldersQuery, IReadOnlyList<DmsFolderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsFolderDto>> Handle(ListFoldersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DmsFolderDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var rows = await folders.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (!viewer.IsManager)
        {
            var denied = await access.DeniedFolderIdsAsync(viewer.Role, cancellationToken).ConfigureAwait(false);
            rows = [.. rows.Where(f => !denied.Contains(f.Id))];
        }

        return [.. rows.OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ThenBy(f => f.Id).Select(mapper.Map<DmsFolderDto>)];
    }
}
