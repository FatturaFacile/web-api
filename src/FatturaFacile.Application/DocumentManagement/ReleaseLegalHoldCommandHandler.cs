// <copyright file="ReleaseLegalHoldCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ReleaseLegalHoldCommand"/>; owners and administrators only. A document that is not held is returned unchanged.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleaseLegalHoldCommandHandler(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReleaseLegalHoldCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(ReleaseLegalHoldCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(ReleaseLegalHoldCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (document.LegalHold)
        {
            var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["legal_hold"] = true, ["legal_hold_reason"] = document.LegalHoldReason };
            document.LegalHold = false;
            document.LegalHoldReason = null;
            document.LegalHoldAt = null;
            document.LegalHoldBy = null;
            documents.Update(document);
            await audit.AppendAsync(
                DmsAudit.LegalHoldReleased,
                document,
                before,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["legal_hold"] = false },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
