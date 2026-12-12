// <copyright file="ApproveRmaAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Application.RmaEngine.Lifecycle;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Handles <see cref="ApproveRmaAuthorizationCommand"/> (Laravel "ApproveRmaAndGenerateReturnLabelHandler"): a refusal records its reason;
/// an approval fixes the approved quantity of every line, books the prepaid return waybill when asked to and moves the return to
/// approved, or to in transit once the label is booked. Only approvers can.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmaLines">The lines of the returns.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="policies">The policy resolver.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="machine">The lifecycle of the return.</param>
/// <param name="labels">The issuer of return labels.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveRmaAuthorizationCommandHandler(
    RmaAuthorizationReader reader,
    IRepository<RmaAuthorizationLine> rmaLines,
    IRepository<Warehouse> warehouses,
    RmaPolicyResolver policies,
    RmaEngineApprovalAccess access,
    RmaStateMachine machine,
    RmaLabelIssuer labels,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveRmaAuthorizationCommand, RmaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(ApproveRmaAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, decimal> ApprovedQuantities(ApproveRmaAuthorizationCommand command, IReadOnlyList<RmaAuthorizationLine> lines)
    {
        var sent = (command.Lines.Value ?? []).GroupBy(l => l.LineId.Value!.Value).ToDictionary(g => g.Key, g => RmaRounding.Fourth(g.Last().ApprovedQty.Value ?? 0m));
        if (sent.Keys.Any(id => lines.All(l => l.Id != id)))
        {
            throw RmaEngineErrors.ForeignApprovalLine();
        }

        var approved = new Dictionary<Guid, decimal>();
        foreach (var line in lines)
        {
            var quantity = sent.Count == 0 ? line.RequestedQty : sent.GetValueOrDefault(line.Id);
            if (quantity < 0 || quantity > line.RequestedQty)
            {
                throw RmaEngineErrors.ApprovedTooMuch(line.Description);
            }

            approved[line.Id] = quantity;
        }

        return approved.Values.Any(q => q > 0m) ? approved : throw RmaEngineErrors.NothingToApprove();
    }

    private async Task<RmaAuthorizationDto> HandleCoreAsync(ApproveRmaAuthorizationCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var actor = currentUser.UserId;
        if (command.RejectionReason.Value is { } reason)
        {
            await machine.RejectAsync(rma, reason, actor, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
        }

        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        var approved = ApprovedQuantities(command, lines);
        if (command.WarehouseId.Value is { } warehouseId)
        {
            if (!await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
            {
                throw RmaEngineErrors.UnknownWarehouse();
            }

            rma.SetWarehouse(warehouseId);
        }

        await machine.TransitionAsync(rma, RmaEngineStatuses.Approved, actor, metadata: null, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            line.Approve(approved[line.Id]);
            rmaLines.Update(line);
        }

        var carrier = command.CarrierCode.Value ?? rma.CarrierCode ?? (await policies.ForAsync(rma.LegalEntityId, cancellationToken).ConfigureAwait(false)).DefaultCarrierCode;
        if (command.GenerateLabel.Value != false && carrier is not null)
        {
            await labels.IssueAsync(rma, carrier, actor, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
