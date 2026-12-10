// <copyright file="GetCpqQuoteDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Documents;

/// <summary>
/// Handles <see cref="GetCpqQuoteDocumentQuery"/>: an unknown kind, a document not yet produced or a missing file answer 404.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="store">The document storage.</param>
public sealed class GetCpqQuoteDocumentQueryHandler(IRepository<CpqQuote> quotes, IQuoteDocumentStore store) : IRequestHandler<GetCpqQuoteDocumentQuery, CpqDocumentFile>
{
    /// <summary>The kind of the signed proposal.</summary>
    public const string Proposal = "proposal";

    /// <summary>The kind of the audit certificate.</summary>
    public const string Certificate = "certificate";

    /// <inheritdoc/>
    public Task<CpqDocumentFile> Handle(GetCpqQuoteDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CpqDocumentFile> HandleCoreAsync(GetCpqQuoteDocumentQuery request, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        var path = request.Kind switch
        {
            Certificate => quote.AuditCertificatePath,
            Proposal => quote.SignedDocumentPath,
            _ => null,
        };
        var content = path is null ? null : await store.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content is null
            ? throw QuotingErrors.Document()
            : new CpqDocumentFile(content, quote.QuoteNumber + "-" + request.Kind + ".pdf", "application/pdf");
    }
}
