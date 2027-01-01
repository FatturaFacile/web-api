// <copyright file="RequisitionDrafter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The requisition drafter.</summary>
/// <param name="requisitions">The requisitions.</param>
/// <param name="lines">The lines.</param>
/// <param name="sequence">The sequence.</param>
/// <param name="currency">The currency.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class RequisitionDrafter(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseRequisitionLine> lines,
    IDocumentSequence sequence,
    CurrencyReader currency,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Runs the create async operation.</summary>
    /// <param name="title">The title.</param>
    /// <param name="justification">The justification.</param>
    /// <param name="drafts">The drafts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="BusinessRuleViolationException">No signed-in user.</exception>
    public Task<PurchaseRequisition> CreateAsync(string title, string justification, IReadOnlyList<RequisitionDraftLine> drafts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(drafts);
        return DraftAsync(title, justification, drafts, cancellationToken);
    }

    private async Task<PurchaseRequisition> DraftAsync(string title, string justification, IReadOnlyList<RequisitionDraftLine> drafts, CancellationToken cancellationToken)
    {
        var requester = currentUser.UserId ?? throw OptimizationErrors.Rule("requester_required");
        var number = await sequence.NextAsync(DocumentTypes.PurchaseRequisition, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
        var requisition = new PurchaseRequisition(number.Number, requester);
        requisition.AssignTenant(tenantProvider.TenantId);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        requisition.Revise(new RequisitionHeader(
            title,
            DepartmentId: null,
            CostCenterId: null,
            ProjectId: null,
            "normal",
            today,
            justification,
            await currency.ReadAsync(cancellationToken).ConfigureAwait(false),
            Notes: null));
        var total = 0m;
        var position = 0;
        foreach (var draft in drafts)
        {
            var amount = Math.Round(draft.Quantity * draft.UnitPrice, 2, MidpointRounding.AwayFromZero);
            total += amount;
            var line = new PurchaseRequisitionLine(requisition.Id, ++position, draft.Description, draft.Quantity);
            line.AssignTenant(tenantProvider.TenantId);
            line.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, CatalogItemId: null, SupplierCatalogId: null, draft.SupplierId, "PCS", draft.UnitPrice, amount, CostCenterId: null, ProjectId: null));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        requisition.SetTotal(total);
        await requisitions.AddAsync(requisition, cancellationToken).ConfigureAwait(false);
        return requisition;
    }
}
