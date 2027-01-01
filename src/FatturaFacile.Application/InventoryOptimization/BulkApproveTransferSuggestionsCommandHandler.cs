// <copyright file="BulkApproveTransferSuggestionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The bulk approve transfer suggestions command handler.</summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="approver">The approver.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BulkApproveTransferSuggestionsCommandHandler(
    IRepository<TransferSuggestion> suggestions,
    TransferApprover approver,
    IUnitOfWork unitOfWork) : IRequestHandler<BulkApproveTransferSuggestionsCommand, BulkApprovalDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<BulkApprovalDto> Handle(BulkApproveTransferSuggestionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkApprovalDto> HandleCoreAsync(BulkApproveTransferSuggestionsCommand request, CancellationToken cancellationToken)
    {
        var ids = request.Ids!.ToArray();
        var found = await suggestions.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var failed = ids.Except(found.Select(s => s.Id)).Select(id => new TransferFailureDto(id, "transfer_suggestion_unknown")).ToList();
        var refused = await approver.ApproveAsync(found, cancellationToken).ConfigureAwait(false);
        failed.AddRange(refused);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BulkApprovalDto(found.Count - refused.Count, failed);
    }
}
