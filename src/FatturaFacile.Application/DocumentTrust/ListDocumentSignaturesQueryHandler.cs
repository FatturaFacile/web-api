// <copyright file="ListDocumentSignaturesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListDocumentSignaturesQuery"/>: only the signatures of a document the caller may see.</summary>
/// <param name="signatures">The signatures.</param>
/// <param name="dmsAccess">The access rules of the document manager.</param>
/// <param name="finder">The document finder.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDocumentSignaturesQueryHandler(
    IRepository<DocumentSignature> signatures,
    DmsAccess dmsAccess,
    DmsDocumentFinder finder,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListDocumentSignaturesQuery, GridResult<DocumentSignatureDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DocumentSignatureDto>> Handle(ListDocumentSignaturesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DocumentSignatureDto>> HandleCoreAsync(ListDocumentSignaturesQuery request, CancellationToken cancellationToken)
    {
        var documentId = request.DocumentId!.Value;
        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        _ = await finder.RequireVisibleAsync(documentId, viewer, cancellationToken).ConfigureAwait(false);
        var ordered = signatures.Query().Where(s => s.DocumentId == documentId).OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationListings.Signatures, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DocumentSignatureDto>);
    }
}
