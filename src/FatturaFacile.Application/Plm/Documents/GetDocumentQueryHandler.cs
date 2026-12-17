// <copyright file="GetDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Reads a document.</summary>
/// <param name="guard">The guard.</param>
/// <param name="reader">The reader.</param>
public sealed class GetDocumentQueryHandler(DocumentGuard guard, DocumentReader reader)
    : IRequestHandler<GetDocumentQuery, DocumentDto>
{
    /// <inheritdoc/>
    public Task<DocumentDto> Handle(GetDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDto> HandleCoreAsync(GetDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await guard.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
