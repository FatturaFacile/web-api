// <copyright file="UpdateRfqCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="UpdateRfqCommand"/> (Laravel "UpdateRfqHandler").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="lineWriter">The RFQ line writer.</param>
/// <param name="invitationSync">The invitation synchronizer.</param>
public sealed class UpdateRfqCommandHandler(
    RfqWorkspace workspace,
    RfqLineWriter lineWriter,
    RfqInvitationSync invitationSync)
    : IRequestHandler<UpdateRfqCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(UpdateRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RfqHeader HeaderOf(Rfq rfq, UpdateRfqCommand request) => new(
        request.Title.HasValue ? request.Title.Value!.Trim() : rfq.Title,
        request.Description ?? rfq.Description,
        request.Currency.HasValue ? request.Currency.Value!.Trim().ToUpperInvariant() : rfq.Currency,
        request.Incoterms ?? rfq.Incoterms,
        request.SubmissionDeadline.HasValue ? RfqDeadline.Normalize(request.SubmissionDeadline.Value!.Value) : rfq.EffectiveDeadline(),
        request.ExpectedDeliveryDate ?? rfq.ExpectedDeliveryDate,
        request.EvaluationWeights is null ? rfq.Weights() : RfqWeightsInput.Resolve(request.EvaluationWeights),
        request.SealedBidding ?? rfq.SealedBidding,
        request.CostCenterId ?? rfq.CostCenterId,
        request.Notes ?? rfq.Notes);

    private async Task<RfqDto> HandleCoreAsync(UpdateRfqCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!RfqStatuses.CanBeEdited(rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} cannot be updated.");
        }

        rfq.Revise(HeaderOf(rfq, request));
        workspace.Update(rfq);
        if (request.Lines is { } lines)
        {
            await lineWriter.ReplaceAsync(rfq, lines, cancellationToken).ConfigureAwait(false);
        }

        if (request.SupplierIds is { } suppliers)
        {
            await invitationSync.SyncAsync(rfq, suppliers, cancellationToken).ConfigureAwait(false);
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["rfq_number"] = rfq.RfqNumber };
        await workspace.RecordAsync(rfq, "updated", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Standard, cancellationToken).ConfigureAwait(false);
    }
}
