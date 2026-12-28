// <copyright file="DeleteToolDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Tools;
using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Handles <see cref="DeleteToolDocumentCommand"/>.</summary>
/// <param name="documents">The drafts.</param>
/// <param name="rules">The draft rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteToolDocumentCommandHandler(IRepository<ToolDocument> documents, ToolDocuments rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteToolDocumentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteToolDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteToolDocumentCommand request, CancellationToken cancellationToken)
    {
        documents.Remove(await rules.RequireAsync(request.Tool, request.Id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
