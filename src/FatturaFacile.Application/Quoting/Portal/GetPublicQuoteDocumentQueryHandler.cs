// <copyright file="GetPublicQuoteDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Documents;
using MediatR;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Handles <see cref="GetPublicQuoteDocumentQuery"/>: the documents of an accepted proposal stay downloadable after the link
/// expired; a document that does not exist answers 404 like an invalid link.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="store">The document store.</param>
public sealed class GetPublicQuoteDocumentQueryHandler(PublicQuoteGate gate, IQuoteDocumentStore store) : IRequestHandler<GetPublicQuoteDocumentQuery, CpqDocumentFile>
{
    /// <inheritdoc/>
    public Task<CpqDocumentFile> Handle(GetPublicQuoteDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CpqDocumentFile> HandleCoreAsync(GetPublicQuoteDocumentQuery request, CancellationToken cancellationToken)
    {
        var quote = await gate.ResolveAsync(request.Token, request.Session, allowClosed: true, cancellationToken).ConfigureAwait(false);
        var path = request.Kind switch
        {
            GetCpqQuoteDocumentQueryHandler.Certificate => quote.AuditCertificatePath,
            GetCpqQuoteDocumentQueryHandler.Proposal => quote.SignedDocumentPath,
            _ => null,
        };
        var content = path is null ? null : await store.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content is null
            ? throw QuotingErrors.Document()
            : new CpqDocumentFile(content, quote.QuoteNumber + "-" + request.Kind + ".pdf", "application/pdf");
    }
}
