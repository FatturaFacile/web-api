// <copyright file="CreateToolDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Tools;
using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Handles <see cref="CreateToolDocumentCommand"/>.</summary>
/// <param name="documents">The drafts.</param>
/// <param name="rules">The draft rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateToolDocumentCommandHandler(IRepository<ToolDocument> documents, ToolDocuments rules, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateToolDocumentCommand, ToolDocumentDto>
{
    /// <inheritdoc/>
    public Task<ToolDocumentDto> Handle(CreateToolDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ToolDocumentDto> HandleCoreAsync(CreateToolDocumentCommand request, CancellationToken cancellationToken)
    {
        ToolDocuments.RequireTool(request.Tool);
        var owner = rules.RequireOwner();
        var existing = await documents.CountAsync(d => d.OwnerUserId == owner && d.Tool == request.Tool, cancellationToken).ConfigureAwait(false);
        if (existing >= ToolDocumentLimits.DocumentsPerTool)
        {
            throw ToolDocumentErrors.TooMany();
        }

        ToolDocument document = new() { OwnerUserId = owner, Tool = request.Tool };
        ToolDocuments.Apply(document, request.Input);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(document);
    }
}
