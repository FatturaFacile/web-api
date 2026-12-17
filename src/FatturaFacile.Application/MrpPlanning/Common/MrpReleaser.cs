// <copyright file="MrpReleaser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Application.ProductionOrders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Releases proposals into draft purchase requisitions and planned production orders.</summary>
/// <param name="items">The items.</param>
/// <param name="parameters">The item parameters.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="runs">The runs.</param>
/// <param name="requisitions">The requisitions.</param>
/// <param name="lines">The requisition lines.</param>
/// <param name="tenantRows">The tenants.</param>
/// <param name="sequence">The document numbering.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="sender">The sender of the production order command.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MrpReleaser(
    IRepository<ManufacturingItem> items,
    IRepository<MrpItemParameter> parameters,
    IRepository<Supplier> suppliers,
    IRepository<MrpRunExecution> runs,
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseRequisitionLine> lines,
    IRepository<Tenant> tenantRows,
    IDocumentSequence sequence,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    ISender sender)
{
    private const string Requisition = "purchase_requisition";

    private const string ProductionOrder = "production_order";

    /// <summary>Releases proposals and marks them with the created documents.</summary>
    /// <param name="proposals">The proposals.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created documents.</returns>
    public Task<MrpReleaseResult> ReleaseAsync(IReadOnlyList<MrpActionProposal> proposals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposals);
        return ReleaseCoreAsync(proposals, cancellationToken);
    }

    private void Mark(MrpActionProposal proposal, string type, Guid id)
    {
        proposal.Status = MrpVocabulary.Released;
        proposal.ReleasedAt = clock.UtcNow;
        proposal.FirmReferenceType = type;
        proposal.FirmReferenceId = id;
    }

    private async Task<MrpReleaseResult> ReleaseCoreAsync(IReadOnlyList<MrpActionProposal> proposals, CancellationToken cancellationToken)
    {
        var ids = proposals.Select(p => p.ItemId).Distinct().ToList();
        var byItem = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var extra = (await parameters.ListAsync(p => ids.Contains(p.ItemId), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.ItemId);
        var requisitionIds = new List<Guid>();
        var orderIds = new List<Guid>();

        var purchases = proposals.Where(p => string.Equals(p.ProposalType, MrpVocabulary.PurchaseProposal, StringComparison.Ordinal)).ToList();
        if (purchases.Count > 0)
        {
            var requester = currentUser.UserId ?? throw MrpErrors.RequesterRequired();
            var wanted = extra.Values.Where(p => p.SupplierId is not null).Select(p => p.SupplierId!.Value).Distinct().ToList();
            var known = (await suppliers.ListAsync(s => wanted.Contains(s.Id), cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToHashSet();
            var runId = purchases[0].RunId;
            var runCode = (await runs.GetByIdAsync(runId, cancellationToken).ConfigureAwait(false))?.RunCode;
            foreach (var group in purchases.GroupBy(p => extra.GetValueOrDefault(p.ItemId)?.SupplierId is { } id && known.Contains(id) ? id : (Guid?)null))
            {
                var requisitionId = await RequisitionAsync((requester, group.Key, "MRP " + runCode), [.. group], byItem, cancellationToken).ConfigureAwait(false);
                requisitionIds.Add(requisitionId);
                foreach (var proposal in group)
                {
                    Mark(proposal, Requisition, requisitionId);
                }
            }
        }

        foreach (var proposal in proposals.Except(purchases))
        {
            var scrap = extra.GetValueOrDefault(proposal.ItemId)?.ScrapPercentage ?? 0m;
            var start = DateOnly.FromDateTime(proposal.PlannedStartAt ?? proposal.ReleaseOrderByDate.ToDateTime(TimeOnly.MinValue));
            var end = DateOnly.FromDateTime(proposal.PlannedEndAt ?? proposal.NeedByDate.ToDateTime(TimeOnly.MinValue));
            var order = await sender.Send(
                new CreateProductionOrderCommand
                {
                    MfgItemId = new(proposal.ItemId),
                    TargetQuantity = new(LotSizing.GoodOutput(proposal.SuggestedOrderQty, scrap)),
                    PlannedStartDate = new(start),
                    PlannedEndDate = new(end < start ? start : end),
                    BomId = new(proposal.BomId),
                    Notes = new("Released from MRP"),
                },
                cancellationToken).ConfigureAwait(false);
            orderIds.Add(order.Id);
            Mark(proposal, ProductionOrder, order.Id);
        }

        return new MrpReleaseResult(requisitionIds, orderIds);
    }

    private async Task<Guid> RequisitionAsync((Guid Requester, Guid? Supplier, string Title) header, IReadOnlyList<MrpActionProposal> group, Dictionary<Guid, ManufacturingItem> byItem, CancellationToken cancellationToken)
    {
        var tenant = await tenantRows.GetByIdAsync(tenants.TenantId!.Value, cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.PurchaseRequisition, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
        var requisition = new PurchaseRequisition(number.Number, header.Requester);
        requisition.AssignTenant(tenants.TenantId);
        requisition.Revise(new RequisitionHeader(
            header.Title,
            DepartmentId: null,
            CostCenterId: null,
            ProjectId: null,
            "normal",
            group.Min(p => p.NeedByDate),
            "Released from MRP proposals",
            tenant?.DefaultCurrency ?? "EUR",
            Notes: null));
        var total = 0m;
        var position = 0;
        foreach (var proposal in group)
        {
            var item = byItem[proposal.ItemId];
            var price = item.StandardUnitCost;
            var lineTotal = Math.Round(proposal.SuggestedOrderQty * price, 2, MidpointRounding.AwayFromZero);
            total += lineTotal;
            var line = new PurchaseRequisitionLine(requisition.Id, ++position, item.ItemCode + " " + item.Name, proposal.SuggestedOrderQty);
            line.AssignTenant(tenants.TenantId);
            line.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, CatalogItemId: null, SupplierCatalogId: null, header.Supplier, item.Uom, price, lineTotal, CostCenterId: null, ProjectId: null));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        requisition.SetTotal(total);
        await requisitions.AddAsync(requisition, cancellationToken).ConfigureAwait(false);
        return requisition.Id;
    }
}
