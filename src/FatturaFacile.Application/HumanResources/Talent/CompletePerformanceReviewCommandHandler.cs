// <copyright file="CompletePerformanceReviewCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="CompletePerformanceReviewCommand"/>.</summary>
/// <param name="reviews">The performance reviews.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CompletePerformanceReviewCommandHandler(IRepository<PerformanceReview> reviews, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<CompletePerformanceReviewCommand, PerformanceReviewDto>
{
    /// <inheritdoc/>
    public Task<PerformanceReviewDto> Handle(CompletePerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PerformanceReviewDto> HandleCoreAsync(CompletePerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await reviews.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TalentErrors.ReviewNotFound();
        if (string.Equals(review.Status, PerformanceReviewStatuses.Completed, StringComparison.Ordinal))
        {
            throw TalentErrors.ReviewCompleted();
        }

        review.Status = PerformanceReviewStatuses.Completed;
        review.IsLocked = false;
        review.CompletedAt = clock.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TalentViews.ReviewOf(review);
    }
}
