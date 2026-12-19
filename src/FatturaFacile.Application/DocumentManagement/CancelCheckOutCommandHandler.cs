// <copyright file="CancelCheckOutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CancelCheckOutCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelCheckOutCommandHandler(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelCheckOutCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(CancelCheckOutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(CancelCheckOutCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (document.CheckedOutBy is not { } holder)
        {
            throw DmsDocumentErrors.NotCheckedOut();
        }

        if (holder != viewer.UserId && !viewer.IsManager)
        {
            throw DmsDocumentErrors.CannotReleaseLock();
        }

        DmsLocks.Release(document);
        documents.Update(document);
        await audit.AppendAsync(
            DmsAudit.CheckOutCancelled,
            document,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["checked_out_by"] = holder },
            after: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
