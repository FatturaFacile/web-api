// <copyright file="ResolveRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="ResolveRmaCommand"/> (Laravel "RmaService::resolve"): an inspected return is settled with a refund, a credit
/// note (its reference is required), a replacement (the inspected goods leave the warehouse) or a repair, by an approver of the
/// returns. The refund defaults to the value of the inspected goods at the price they were sold at. The accepted warranty claims of
/// the return move to resolved.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="claims">The warranty claims.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveRmaCommandHandler(
    RmaReader reader,
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    IRepository<WarrantyClaim> claims,
    RmaStockBooker booker,
    ReturnsApprovalAccess access,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ResolveRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(ResolveRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaDto> HandleCoreAsync(ResolveRmaCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!RmaStatuses.CanMove(rma.Status, RmaStatuses.Resolved))
        {
            throw ReturnsErrors.Transition(rma.Status, RmaStatuses.Resolved);
        }

        var type = command.ResolutionType.Value!;
        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        decimal? refund = null;
        if (string.Equals(type, RmaResolutionTypes.Refund, StringComparison.Ordinal) || string.Equals(type, RmaResolutionTypes.CreditNote, StringComparison.Ordinal))
        {
            refund = ReturnEligibilityCalculator.Cents(command.RefundAmount.Value ?? lines.Sum(l => l.QuantityInspected * l.UnitPrice));
            if (string.Equals(type, RmaResolutionTypes.CreditNote, StringComparison.Ordinal) && string.IsNullOrWhiteSpace(command.CreditNoteReference.Value))
            {
                throw ReturnsErrors.NoCreditNoteReference();
            }
        }

        if (string.Equals(type, RmaResolutionTypes.Replacement, StringComparison.Ordinal))
        {
            await IssueReplacementAsync(rma, lines, command.WarehouseId.Value, cancellationToken).ConfigureAwait(false);
        }

        rma.Resolve(clock.UtcNow, type, refund, string.Equals(type, RmaResolutionTypes.CreditNote, StringComparison.Ordinal) ? command.CreditNoteReference.Value : null, command.Notes.Value);
        rmas.Update(rma);
        foreach (var claim in await claims.ListAsync(c => c.RmaId == rma.Id && c.Status == WarrantyClaimStatuses.Accepted, cancellationToken).ConfigureAwait(false))
        {
            claim.Resolve(clock.UtcNow);
            claims.Update(claim);
        }

        await events.RecordAsync(
            CreateRmaCommandHandler.EventType,
            rma.Id,
            "rma_resolved",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["resolution_type"] = type, ["refund_amount"] = refund },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }

    private async Task IssueReplacementAsync(Rma rma, IReadOnlyList<RmaLine> lines, Guid? requested, CancellationToken cancellationToken)
    {
        var warehouseId = await booker.WarehouseAsync(requested ?? rma.WarehouseId, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines.Where(l => l.QuantityInspected > 0).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
        {
            _ = await booker.IssueAsync(line.ProductId, line.QuantityInspected, warehouseId, rma.Id, "Replacement for return " + rma.RmaNumber, cancellationToken).ConfigureAwait(false);
        }
    }
}
