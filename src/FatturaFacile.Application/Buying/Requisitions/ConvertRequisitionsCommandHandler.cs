// <copyright file="ConvertRequisitionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="ConvertRequisitionsCommand"/> (Laravel "ConvertRequisitionsToProcurementHandler"): checks the lines,
/// creates the draft RFQ or purchase order, records one traceability link per requisition line, books the converted
/// quantity on the lines (an order also books the ordered quantity) and moves each requisition to "partially_converted" or
/// "converted" from the state of all its lines.
/// </summary>
/// <param name="planner">The checker of the request.</param>
/// <param name="orderConverter">The creator of the draft order.</param>
/// <param name="rfqConverter">The creator of the draft RFQ.</param>
/// <param name="lineWriter">The requisition line writer (reads the lines of a requisition).</param>
/// <param name="links">The document link repository.</param>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lines">The requisition line repository.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertRequisitionsCommandHandler(
    RequisitionConversionPlanner planner,
    RequisitionOrderConverter orderConverter,
    RequisitionRfqConverter rfqConverter,
    RequisitionLineWriter lineWriter,
    IRepository<RequisitionDocumentLink> links,
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseRequisitionLine> lines,
    RequisitionAccess access,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertRequisitionsCommand, ConversionResult>
{
    /// <summary>
    /// Resolves the status of a requisition from the conversion state of its lines (Laravel "resolveHeaderConversionStatus").
    /// </summary>
    /// <param name="requisitionLines">The lines of the requisition.</param>
    /// <returns>"approved" when nothing is converted, "converted" when every line is, else "partially_converted".</returns>
    public static string HeaderStatusOf(IReadOnlyList<PurchaseRequisitionLine> requisitionLines)
    {
        ArgumentNullException.ThrowIfNull(requisitionLines);
        if (requisitionLines.Count == 0 || requisitionLines.All(l => l.ConvertedQuantity <= 0m))
        {
            return RequisitionStatuses.Approved;
        }

        var complete = requisitionLines.All(l => l.ConvertedQuantity >= l.Quantity);
        return complete ? RequisitionStatuses.Converted : RequisitionStatuses.PartiallyConverted;
    }

    /// <inheritdoc/>
    public Task<ConversionResult> Handle(ConvertRequisitionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConversionResult> HandleCoreAsync(ConvertRequisitionsCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureCanConvertAsync(cancellationToken).ConfigureAwait(false);
        var plan = await planner.PlanAsync(command.Items!, cancellationToken).ConfigureAwait(false);
        var consolidation = RequisitionLineConsolidator.Consolidate(plan.Prepared, command.ConsolidateMatchingItems);
        var toOrder = string.Equals(command.TargetType, ConversionTargets.PurchaseOrder, StringComparison.Ordinal);
        var now = clock.UtcNow;
        var document = toOrder
            ? await orderConverter.CreateAsync(command.SupplierId, plan, consolidation.DocumentLines, command, cancellationToken).ConfigureAwait(false)
            : await rfqConverter.CreateAsync(plan, consolidation.DocumentLines, command, now, cancellationToken).ConfigureAwait(false);
        var created = await RecordLinksAsync(plan, consolidation, document, toOrder, cancellationToken).ConfigureAwait(false);
        foreach (var (lineId, added) in plan.QuantityByLine)
        {
            var line = plan.Lines[lineId];
            line.AddConverted(added, ordered: toOrder);
            lines.Update(line);
        }

        foreach (var requisition in plan.Requisitions)
        {
            var stored = await lineWriter.ListAsync(requisition.Id, cancellationToken).ConfigureAwait(false);

            // The converted quantities are not saved yet: the status comes from the changed lines, not from the stored ones.
            requisition.SetFlowStatus(HeaderStatusOf([.. stored.Select(l => plan.Lines.GetValueOrDefault(l.Id) ?? l)]), now, locked: true);
            requisitions.Update(requisition);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ConversionResult(
            command.TargetType!,
            document.Id,
            document.Number,
            mapper.Map<IReadOnlyList<RequisitionDocumentLinkDto>>(created),
            [.. plan.Requisitions.Select(r => new ConvertedRequisitionDto(r.Id, r.RequisitionNumber, r.Status, r.ConvertedAt))]);
    }

    private async Task<List<RequisitionDocumentLink>> RecordLinksAsync(ConversionPlan plan, ConsolidationResult consolidation, ConvertedDocument document, bool toOrder, CancellationToken cancellationToken)
    {
        var actor = access.RequireUserId();
        var target = toOrder ? RequisitionDocumentLink.OrderTarget : RequisitionDocumentLink.RfqTarget;
        var created = new List<RequisitionDocumentLink>();
        for (var index = 0; index < plan.Prepared.Count; index++)
        {
            var prepared = plan.Prepared[index];
            var link = new RequisitionDocumentLink(prepared.RequisitionId, prepared.RequisitionLineId, target, document.Id, document.Number, prepared.Quantity);
            link.AssignTenant(tenants.TenantId);
            link.SetOrigin(document.LineIds[consolidation.DocumentIndexOf[index]], actor);
            await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
            created.Add(link);
        }

        return created;
    }
}
