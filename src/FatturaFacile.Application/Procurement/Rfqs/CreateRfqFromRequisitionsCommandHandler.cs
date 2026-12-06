// <copyright file="CreateRfqFromRequisitionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="CreateRfqFromRequisitionsCommand"/>.
/// </summary>
/// <param name="sourcing">The requisition sourcing.</param>
/// <param name="creator">The RFQ creator.</param>
/// <param name="workspace">The RFQ workspace.</param>
public sealed class CreateRfqFromRequisitionsCommandHandler(RfqRequisitionSourcing sourcing, RfqCreator creator, RfqWorkspace workspace)
    : IRequestHandler<CreateRfqFromRequisitionsCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(CreateRfqFromRequisitionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(CreateRfqFromRequisitionsCommand request, CancellationToken cancellationToken)
    {
        var quotable = await sourcing.QuotableLinesAsync(request.PurchaseRequisitionIds, request.LineIds, cancellationToken).ConfigureAwait(false);
        if (quotable.Count == 0)
        {
            throw ProcurementErrors.RuleViolation("purchase_requisition_ids", "Selected requisitions have no open unquoted lines remaining.");
        }

        var consolidation = RfqLineConsolidator.Build(quotable, request.ConsolidateMatchingItems);
        var rfq = await creator.CreateAsync(
            new RfqDraft
            {
                Title = request.Title ?? string.Empty,
                Description = request.Description,
                Currency = ProcurementInputs.Text(request.Currency) ?? quotable[0].Currency,
                Incoterms = request.Incoterms,
                Deadline = RfqDeadline.Resolve(request.SubmissionDeadline, response: null) ?? DateTime.UnixEpoch,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Weights = RfqWeightsInput.Resolve(request.EvaluationWeights),
                SealedBidding = request.SealedBidding,
                PurchaseRequisitionId = request.PurchaseRequisitionIds.Distinct().Take(2).Count() == 1 ? request.PurchaseRequisitionIds[0] : null,
                CostCenterId = quotable[0].CostCenterId,
                Notes = request.Notes,
                SupplierIds = request.SupplierIds,
                Lines = consolidation.Lines,
            },
            cancellationToken).ConfigureAwait(false);
        if (consolidation.ExtraLocks.Count > 0)
        {
            await sourcing.LockAsync(consolidation.ExtraLocks, cancellationToken).ConfigureAwait(false);
            await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        }

        return await workspace.PresentAsync(rfq, RfqInclude.Standard, cancellationToken).ConfigureAwait(false);
    }
}
