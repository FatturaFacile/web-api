// <copyright file="ListBulkDuplicateReviewsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="ListBulkDuplicateReviewsQuery"/>.</summary>
/// <param name="reader">The operations.</param>
/// <param name="reviews">The reviews.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBulkDuplicateReviewsQueryHandler(BulkOperationReader reader, IRepository<BulkDuplicateReview> reviews, IMapper mapper) : IRequestHandler<ListBulkDuplicateReviewsQuery, IReadOnlyList<BulkDuplicateReviewDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BulkDuplicateReviewDto>> Handle(ListBulkDuplicateReviewsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BulkDuplicateReviewDto>> HandleCoreAsync(ListBulkDuplicateReviewsQuery request, CancellationToken cancellationToken)
    {
        _ = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await reviews.ListAsync(r => r.BulkOperationId == request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<BulkDuplicateReviewDto>>(rows.OrderBy(r => r.RowNumber).ToList());
    }
}
