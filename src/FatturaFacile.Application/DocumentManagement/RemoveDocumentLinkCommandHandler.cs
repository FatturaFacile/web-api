// <copyright file="RemoveDocumentLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="RemoveDocumentLinkCommand"/>.</summary>
/// <param name="links">The links.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveDocumentLinkCommandHandler(
    IRepository<DmsDocumentLink> links,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveDocumentLinkCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemoveDocumentLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemoveDocumentLinkCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var link = (await links.ListAsync(l => l.Id == request.LinkId && l.DocumentId == document.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DmsDocumentErrors.LinkNotFound();
        links.Remove(link);
        await audit.AppendAsync(
            DmsAudit.Unlinked,
            document,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["linkable_type"] = link.LinkableType, ["linkable_id"] = link.LinkableId },
            after: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
