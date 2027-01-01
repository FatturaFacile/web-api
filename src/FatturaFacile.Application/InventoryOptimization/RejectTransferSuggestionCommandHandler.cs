// <copyright file="RejectTransferSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The reject transfer suggestion command handler.</summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="calculations">The calculations.</param>
/// <param name="names">The names.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectTransferSuggestionCommandHandler(
    IRepository<TransferSuggestion> suggestions,
    IRepository<SafetyStockCalculation> calculations,
    WarehouseNames names,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RejectTransferSuggestionCommand, TransferSuggestionDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<TransferSuggestionDto> Handle(RejectTransferSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferSuggestionDto> HandleCoreAsync(RejectTransferSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = await suggestions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("transfer_suggestion_unknown");
        if (!string.Equals(suggestion.Status, OptimizationVocabulary.TransferPending, StringComparison.Ordinal))
        {
            throw OptimizationErrors.Conflict(TransferApprover.NotPending, ("status", suggestion.Status));
        }

        suggestion.Status = OptimizationVocabulary.TransferRejected;
        suggestion.RejectedBy = currentUser.UserId;
        suggestion.RejectedAt = clock.UtcNow;
        suggestion.RejectionReason = request.Reason;
        suggestions.Update(suggestion);
        await MoveToPurchaseAsync(suggestion, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptimizationViews.Transfer(suggestion, await names.LoadAsync(cancellationToken).ConfigureAwait(false));
    }

    private async Task MoveToPurchaseAsync(TransferSuggestion rejected, CancellationToken cancellationToken)
    {
        // The refused quantity goes back to the purchase suggestion of the destination.
        var rows = await calculations
            .ListAsync(c => c.StockItemId == rejected.StockItemId && c.WarehouseId == rejected.DestinationWarehouseId, cancellationToken)
            .ConfigureAwait(false);
        var calculation = rows.OrderByDescending(c => c.CalculationDate).FirstOrDefault();
        if (calculation is null)
        {
            return;
        }

        var sameRoute = await suggestions
            .ListAsync(s => s.StockItemId == rejected.StockItemId && s.DestinationWarehouseId == rejected.DestinationWarehouseId, cancellationToken)
            .ConfigureAwait(false);
        var stillOpen = sameRoute.Any(s => s.Id != rejected.Id
            && (string.Equals(s.Status, OptimizationVocabulary.TransferPending, StringComparison.Ordinal)
                || string.Equals(s.Status, OptimizationVocabulary.TransferApproved, StringComparison.Ordinal)));
        calculation.SuggestedPoQty += rejected.SuggestedQty;
        calculation.SuggestedAction = stillOpen ? OptimizationVocabulary.ActionInternalTransfer : OptimizationVocabulary.ActionExternalPo;
        calculations.Update(calculation);
    }
}
