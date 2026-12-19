// <copyright file="CheckOutDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CheckOutDocumentCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CheckOutDocumentCommandHandler(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CheckOutDocumentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(CheckOutDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(CheckOutDocumentCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        if (DmsLocks.HeldByOther(document, viewer, now))
        {
            throw DmsDocumentErrors.CheckedOutByOther();
        }

        document.CheckedOutBy = viewer.UserId;
        document.CheckedOutAt = now;
        document.CheckoutNote = request.Note;
        document.LockExpiresAt = now.AddMinutes(request.ExpiresInMinutes ?? DmsLocks.DefaultMinutes);
        documents.Update(document);
        await audit.AppendAsync(
            DmsAudit.CheckedOut,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["lock_expires_at"] = document.LockExpiresAt, ["note"] = document.CheckoutNote },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
