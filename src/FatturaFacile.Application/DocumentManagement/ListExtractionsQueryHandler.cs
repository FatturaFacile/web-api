// <copyright file="ListExtractionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListExtractionsQuery"/>.</summary>
/// <param name="extractions">The extractions.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListExtractionsQueryHandler(IRepository<DmsExtraction> extractions, DmsAccess access, DmsDocumentFinder finder, IMapper mapper)
    : IRequestHandler<ListExtractionsQuery, IReadOnlyList<DmsExtractionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsExtractionDto>> Handle(ListExtractionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DmsExtractionDto>> HandleCoreAsync(ListExtractionsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var rows = await extractions.ListAsync(e => e.DocumentId == document.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).Select(e => DmsExtractionJson.Present(mapper, e))];
    }
}
