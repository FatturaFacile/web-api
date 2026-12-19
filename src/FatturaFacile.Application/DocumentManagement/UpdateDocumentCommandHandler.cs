// <copyright file="UpdateDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="UpdateDocumentCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateDocumentCommandHandler(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDocumentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(UpdateDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(UpdateDocumentCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (request.IsConfidential.HasValue)
        {
            DmsDocumentFinder.RequireClassifier(viewer);
        }

        var before = new Dictionary<string, object?>(StringComparer.Ordinal);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (request.Title.HasValue)
        {
            before["title"] = document.Title;
            var oldLength = document.Title.Length;
            document.Title = request.Title.Value!.Trim();
            after["title"] = document.Title;
            document.SearchText = string.Concat(document.Title.ToLowerInvariant(), document.SearchText.AsSpan(Math.Min(oldLength, document.SearchText.Length)));
        }

        if (request.Status.HasValue)
        {
            before["status"] = document.Status;
            document.Status = request.Status.Value!;
            after["status"] = document.Status;
        }

        if (request.IsConfidential.HasValue)
        {
            before["is_confidential"] = document.IsConfidential;
            document.IsConfidential = request.IsConfidential.Value == true;
            after["is_confidential"] = document.IsConfidential;
        }

        documents.Update(document);
        await audit.AppendAsync(DmsAudit.Updated, document, before, after, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
