// <copyright file="CreateRfqCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="CreateRfqCommand"/>.
/// </summary>
/// <param name="creator">The RFQ creator.</param>
/// <param name="workspace">The RFQ workspace.</param>
public sealed class CreateRfqCommandHandler(RfqCreator creator, RfqWorkspace workspace) : IRequestHandler<CreateRfqCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(CreateRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(CreateRfqCommand request, CancellationToken cancellationToken)
    {
        var rfq = await creator.CreateAsync(
            new RfqDraft
            {
                Title = request.Title ?? string.Empty,
                Description = request.Description,
                Currency = request.Currency ?? string.Empty,
                Incoterms = request.Incoterms,
                Deadline = RfqDeadline.Resolve(request.SubmissionDeadline, request.ResponseDeadline) ?? DateTime.UnixEpoch,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Weights = RfqWeightsInput.Resolve(request.EvaluationWeights),
                SealedBidding = request.SealedBidding,
                PurchaseRequisitionId = request.PurchaseRequisitionId,
                CostCenterId = request.CostCenterId,
                Notes = request.Notes,
                SupplierIds = request.SupplierIds,
                Lines = request.Lines,
            },
            cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Standard, cancellationToken).ConfigureAwait(false);
    }
}
