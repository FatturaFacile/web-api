// <copyright file="ResolveBulkDuplicateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="ResolveBulkDuplicateCommand"/>.</summary>
/// <param name="reader">The operations.</param>
/// <param name="operations">The operation table.</param>
/// <param name="reviews">The reviews.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="adapters">The adapters.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ResolveBulkDuplicateCommandHandler(BulkOperationReader reader, IRepository<BulkOperation> operations, IRepository<BulkDuplicateReview> reviews, IRepository<BulkOperationSnapshot> snapshots, BulkRecordAdapters adapters, ICurrentUserService currentUser, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ResolveBulkDuplicateCommand, BulkDuplicateReviewDto>
{
    /// <inheritdoc/>
    public Task<BulkDuplicateReviewDto> Handle(ResolveBulkDuplicateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkDuplicateReviewDto> HandleCoreAsync(ResolveBulkDuplicateCommand request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var review = await reviews.GetByIdAsync(request.ReviewId, cancellationToken).ConfigureAwait(false);
        if (review is null || review.BulkOperationId != operation.Id)
        {
            throw new EntityNotFoundException("bulk_review_not_found", "The duplicate does not exist.", parameters: null);
        }

        if (!string.Equals(review.Status, BulkReviewStatuses.Pending, StringComparison.Ordinal))
        {
            throw BulkTexts.Conflict("review_already_resolved");
        }

        if (!string.Equals(operation.Status, BulkOperationStatuses.Completed, StringComparison.Ordinal))
        {
            throw BulkTexts.Conflict("operation_not_completed");
        }

        // Claim the operation first: two concurrent decisions cannot both pass the version.
        operation.Version++;
        operations.Update(operation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var adapter = adapters.For(review.EntityType);
        var entity = BulkEntityRegistry.Find(review.EntityType)!;
        var payload = BulkJson.Deserialize<BulkReviewPayload>(review.PayloadJson);
        var sequence = await snapshots.CountAsync(s => s.BulkOperationId == request.Id, cancellationToken).ConfigureAwait(false);
        var snapshot = new BulkOperationSnapshot { BulkOperationId = operation.Id, EntityType = entity.Key, Sequence = sequence };
        if (string.Equals(request.Action, "merge", StringComparison.Ordinal))
        {
            var values = BulkImportPipeline.UpdateValues(entity, payload.Attributes, BulkValueNames.MergeNonEmpty);
            var change = await adapter.UpdateAsync(entity.Key, review.MatchedRecordId, values, cancellationToken).ConfigureAwait(false);
            if (change is not null)
            {
                snapshot.RecordId = review.MatchedRecordId;
                snapshot.BeforeJson = BulkJson.Serialize(change.Before);
                snapshot.AfterJson = BulkJson.Serialize(change.After);
                await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
            }

            operation.SuccessRows++;
            review.Status = BulkReviewStatuses.Merged;
        }
        else if (string.Equals(request.Action, "keep_both", StringComparison.Ordinal))
        {
            var row = new BulkRow(review.RowNumber);
            foreach (var (column, value) in payload.Defaults)
            {
                row.Defaults[column] = value;
            }

            foreach (var (column, value) in payload.Attributes)
            {
                row.Values[column] = value;
            }

            snapshot.RecordId = await adapter.CreateAsync(entity.Key, row.Effective(), cancellationToken).ConfigureAwait(false);
            snapshot.IsCreation = true;
            await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
            operation.SuccessRows++;
            review.Status = BulkReviewStatuses.Kept;
        }
        else
        {
            review.Status = BulkReviewStatuses.Dismissed;
        }

        review.ResolvedAt = DateTime.UtcNow;
        review.ResolvedBy = currentUser.UserId;
        reviews.Update(review);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BulkDuplicateReviewDto>(review);
    }
}
