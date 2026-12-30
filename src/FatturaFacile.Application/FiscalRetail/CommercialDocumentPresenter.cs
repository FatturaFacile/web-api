// <copyright file="CommercialDocumentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Builds the answer of a commercial document with its lines.</summary>
/// <param name="documents">The documents.</param>
/// <param name="lines">The lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommercialDocumentPresenter(IRepository<CommercialDocument> documents, IRepository<CommercialDocumentLine> lines, IMapper mapper)
{
    /// <summary>Gets a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document with its lines.</returns>
    /// <exception cref="EntityNotFoundException">The document does not exist in the tenant.</exception>
    public async Task<CommercialDocumentDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CommercialDocument), id);
        var rows = await lines.ListAsync(l => l.CommercialDocumentId == id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CommercialDocumentDto>(document) with
        {
            Lines = [.. rows.OrderBy(l => l.Position).Select(mapper.Map<CommercialDocumentLineDto>)],
        };
    }
}
