// <copyright file="ApproveTransferSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The approve transfer suggestion command handler.</summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="approver">The approver.</param>
/// <param name="names">The names.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveTransferSuggestionCommandHandler(
    IRepository<TransferSuggestion> suggestions,
    TransferApprover approver,
    WarehouseNames names,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveTransferSuggestionCommand, TransferSuggestionDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<TransferSuggestionDto> Handle(ApproveTransferSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferSuggestionDto> HandleCoreAsync(ApproveTransferSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = await suggestions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("transfer_suggestion_unknown");
        var failed = await approver.ApproveAsync([suggestion], cancellationToken).ConfigureAwait(false);
        if (failed.Count > 0)
        {
            throw OptimizationErrors.Conflict(failed[0].Reason, ("status", suggestion.Status));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptimizationViews.Transfer(suggestion, await names.LoadAsync(cancellationToken).ConfigureAwait(false));
    }
}
