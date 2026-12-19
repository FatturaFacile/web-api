// <copyright file="AddDocumentLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="AddDocumentLinkCommand"/>; a link that already exists is not made twice.</summary>
/// <param name="links">The links.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="targets">The records a document can be linked to.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddDocumentLinkCommandHandler(
    IRepository<DmsDocumentLink> links,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsLinkTargets targets,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddDocumentLinkCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(AddDocumentLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(AddDocumentLinkCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var type = request.LinkableType!.Trim();
        var target = request.LinkableId!.Value;
        var label = await targets.RequireAsync(type, target, cancellationToken).ConfigureAwait(false);
        if (!await links.AnyAsync(l => l.DocumentId == document.Id && l.LinkableType == type && l.LinkableId == target, cancellationToken).ConfigureAwait(false))
        {
            await links.AddAsync(new DmsDocumentLink { DocumentId = document.Id, LinkableType = type, LinkableId = target }, cancellationToken).ConfigureAwait(false);
            await audit.AppendAsync(
                DmsAudit.Linked,
                document,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["linkable_type"] = type, ["linkable_id"] = target, ["label"] = label },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
