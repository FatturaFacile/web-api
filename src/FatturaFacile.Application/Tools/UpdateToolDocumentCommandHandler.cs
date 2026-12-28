// <copyright file="UpdateToolDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Tools;
using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Handles <see cref="UpdateToolDocumentCommand"/>.</summary>
/// <param name="documents">The drafts.</param>
/// <param name="rules">The draft rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateToolDocumentCommandHandler(IRepository<ToolDocument> documents, ToolDocuments rules, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateToolDocumentCommand, ToolDocumentDto>
{
    /// <inheritdoc/>
    public Task<ToolDocumentDto> Handle(UpdateToolDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ToolDocumentDto> HandleCoreAsync(UpdateToolDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await rules.RequireAsync(request.Tool, request.Id, cancellationToken).ConfigureAwait(false);
        if (document.LockVersion != request.Input.LockVersion)
        {
            throw ToolDocumentErrors.Stale();
        }

        ToolDocuments.Apply(document, request.Input);
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(document);
    }
}
