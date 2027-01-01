// <copyright file="ListCrmSegmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Handles <see cref="ListCrmSegmentsQuery"/>.</summary>
/// <param name="segments">The segments.</param>
public sealed class ListCrmSegmentsQueryHandler(IRepository<CrmSegment> segments)
    : IRequestHandler<ListCrmSegmentsQuery, IReadOnlyList<CrmSegmentDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CrmSegmentDto>> Handle(ListCrmSegmentsQuery request, CancellationToken cancellationToken)
    {
        var rows = await segments.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).Select(s => CrmSegmentDto.From(s))];
    }
}
