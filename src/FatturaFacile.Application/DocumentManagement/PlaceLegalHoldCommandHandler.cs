// <copyright file="PlaceLegalHoldCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="PlaceLegalHoldCommand"/>; owners and administrators only. Placing a hold again replaces the reason.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PlaceLegalHoldCommandHandler(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PlaceLegalHoldCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(PlaceLegalHoldCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(PlaceLegalHoldCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["legal_hold"] = document.LegalHold, ["legal_hold_reason"] = document.LegalHoldReason };
        document.LegalHold = true;
        document.LegalHoldReason = request.Reason!.Trim();
        document.LegalHoldAt = clock.UtcNow;
        document.LegalHoldBy = viewer.UserId;
        documents.Update(document);
        await audit.AppendAsync(
            DmsAudit.LegalHoldPlaced,
            document,
            before,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["legal_hold"] = true, ["legal_hold_reason"] = document.LegalHoldReason },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
