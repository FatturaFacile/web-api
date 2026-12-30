// <copyright file="ListSdsRevisionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the revisions.</summary>
/// <param name="products">The products dependency.</param>
/// <param name="revisions">The revisions dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListSdsRevisionsQueryHandler(
    DangerousProducts products,
    IRepository<SdsDocumentRevision> revisions,
    IMapper mapper)
    : IRequestHandler<ListSdsRevisionsQuery, IReadOnlyList<SdsRevisionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SdsRevisionDto>> Handle(ListSdsRevisionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SdsRevisionDto>> HandleCoreAsync(ListSdsRevisionsQuery request, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(request.ProductId, cancellationToken).ConfigureAwait(false);
        var id = product.Id;
        var language = request.Language;
        var found = await revisions.ListAsync(r => r.ProductId == id && (language == null || r.Language == language), cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<SdsRevisionDto>>(found.OrderByDescending(r => r.RevisionDate).ThenByDescending(r => r.CreatedAt).ToList());
    }
}
