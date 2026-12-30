// <copyright file="RollbackBulkOperationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="RollbackBulkOperationCommand"/>.</summary>
/// <param name="reader">The operations.</param>
/// <param name="operations">The operation table.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="reviews">The reviews.</param>
/// <param name="adapters">The adapters.</param>
/// <param name="references">The reference finder.</param>
/// <param name="guard">The scope guard.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RollbackBulkOperationCommandHandler(BulkOperationReader reader, IRepository<BulkOperation> operations, IRepository<BulkOperationSnapshot> snapshots, IRepository<BulkDuplicateReview> reviews, BulkRecordAdapters adapters, IBulkReferenceInspector references, BulkScopeGuard guard, ICurrentUserService currentUser, IUnitOfWork unitOfWork) : IRequestHandler<RollbackBulkOperationCommand, BulkOperationDto>
{
    /// <inheritdoc/>
    public Task<BulkOperationDto> Handle(RollbackBulkOperationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkOperationDto> HandleCoreAsync(RollbackBulkOperationCommand request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!BulkOperationRules.CanRollback(operation))
        {
            throw BulkTexts.Conflict("not_reversible");
        }

        if (!guard.Covers(operation.EntityType, BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson).Scope))
        {
            // The records of another company or branch cannot be seen, so they cannot be restored.
            throw BulkTexts.Conflict("not_reversible");
        }

        var adapter = adapters.For(operation.EntityType);
        var steps = (await snapshots.ListAsync(s => s.BulkOperationId == request.Id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(s => s.Sequence).ToList();
        var created = steps.Where(s => s.IsCreation).Select(s => s.RecordId).ToList();
        if (created.Count > 0)
        {
            var blocked = await references.FindReferencedAsync(adapter.RecordType, adapter.ReferenceSuffixes, created, cancellationToken).ConfigureAwait(false);
            if (blocked.Count > 0)
            {
                throw BulkTexts.Conflict("rollback_blocked", blocked.Count);
            }
        }

        operation.Status = BulkOperationStatuses.RolledBack;
        operation.RolledBackAt = DateTime.UtcNow;
        operation.Version++;
        operations.Update(operation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        foreach (var step in steps.Where(s => !s.IsCreation))
        {
            var before = BulkJson.Deserialize<Dictionary<string, string?>>(step.BeforeJson);
            _ = await adapter.UpdateAsync(operation.EntityType, step.RecordId, before, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var id in created)
        {
            await adapter.RemoveAsync(id, cancellationToken).ConfigureAwait(false);
        }

        var pending = await reviews.ListAsync(r => r.BulkOperationId == request.Id && r.Status == BulkReviewStatuses.Pending, cancellationToken).ConfigureAwait(false);
        foreach (var review in pending)
        {
            review.Status = BulkReviewStatuses.Dismissed;
            review.ResolvedAt = operation.RolledBackAt;
            review.ResolvedBy = currentUser.UserId;
            reviews.Update(review);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
    }
}
