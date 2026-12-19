// <copyright file="ListTagsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListTagsQuery"/>.</summary>
/// <param name="tags">The tags.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTagsQueryHandler(IRepository<DmsTag> tags, IMapper mapper)
    : IRequestHandler<ListTagsQuery, IReadOnlyList<DmsTagItemDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsTagItemDto>> Handle(ListTagsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DmsTagItemDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await tags.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Id).Select(mapper.Map<DmsTagItemDto>)];
    }
}
