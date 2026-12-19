// <copyright file="DeleteFolderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="DeleteFolderCommand"/>: a folder with folders or documents in it stays.</summary>
/// <param name="folders">The folders.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteFolderCommandHandler(
    IRepository<DmsFolder> folders,
    IRepository<DmsDocument> documents,
    DmsAccess access,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteFolderCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteFolderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteFolderCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var folder = await folders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsFolderErrors.NotFound();
        if (await folders.AnyAsync(f => f.ParentId == folder.Id, cancellationToken).ConfigureAwait(false)
            || await documents.AnyAsync(d => d.FolderId == folder.Id, cancellationToken).ConfigureAwait(false))
        {
            throw DmsFolderErrors.NotEmpty();
        }

        folders.Remove(folder);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
