// <copyright file="EfWorkflowSubjectDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Project = FatturaFacile.Domain.Entities.Project;
using Quote = FatturaFacile.Domain.Sales.Quote;

namespace FatturaFacile.Infrastructure.Workflows;

/// <summary>Looks up the documents of each subject type in the current tenant; the query filters also apply.</summary>
/// <param name="context">The database context.</param>
/// <param name="tenant">The current tenant.</param>
public sealed class EfWorkflowSubjectDirectory(ApplicationDbContext context, ITenantProvider tenant) : IWorkflowSubjectDirectory
{
    private static readonly FrozenSet<string> _handled = FrozenSet.Create(
        StringComparer.Ordinal,
        [
            "dms_document", "expense_report", "inventory_adjustment", "leave_request", "passive_invoice", "project", "project_budget",
            "project_change_order", "project_cost_entry", "purchase_order", "purchase_requisition", "sales_quote", "three_way_match",
        ]);

    /// <inheritdoc/>
    public bool Handles(string subjectType) => _handled.Contains(subjectType);

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, WorkflowSubjectFacts>> LookupAsync(
        string subjectType,
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var tenantId = tenant.TenantId;
        var projectTenant = tenantId ?? Guid.Empty;
        return subjectType switch
        {
            "dms_document" => ReadAsync<DmsDocument>(d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.Title), cancellationToken),
            "expense_report" => ReadAsync<ExpenseReport>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.ReportNumber, d.TotalAmount, d.Currency), cancellationToken),
            "inventory_adjustment" => ReadAsync<InventoryAdjustment>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.AdjustmentNumber, Math.Abs(d.NetValuationChange)), cancellationToken),
            "leave_request" => LeaveAsync(ids, cancellationToken),
            "passive_invoice" => ReadAsync<PassiveInvoice>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.InvoiceNumber, d.TotalAmount, d.Currency), cancellationToken),
            "project" => ReadAsync<Project>(
                d => d.TenantId == projectTenant && ids.Contains(d.Id), d => d.Id, d => new(d.ProjectCode + " " + d.Name, d.PlannedCost), cancellationToken),
            "project_budget" => ReadAsync<PrjBudget>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.Id.ToString()), cancellationToken),
            "project_change_order" => ReadAsync<PrjChangeOrder>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.OrderNumber, d.CostImpactAmount), cancellationToken),
            "project_cost_entry" => ReadAsync<PrjCostEntry>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.CostCategory, d.TotalCost), cancellationToken),
            "purchase_order" => ReadAsync<PurchaseOrder>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.OrderNumber, d.TotalGross, d.Currency), cancellationToken),
            "purchase_requisition" => ReadAsync<PurchaseRequisition>(
                d => d.TenantId == tenantId && ids.Contains(d.Id),
                d => d.Id,
                d => new(d.RequisitionNumber, d.TotalEstimatedAmount, d.Currency),
                cancellationToken),
            "sales_quote" => ReadAsync<Quote>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.QuoteNumber, d.TotalGross, d.Currency), cancellationToken),
            "three_way_match" => ReadAsync<ThreeWayMatchLog>(
                d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.PurchaseOrderId.ToString(), d.InvoiceTotalAmount), cancellationToken),
            _ => Task.FromResult<IReadOnlyDictionary<Guid, WorkflowSubjectFacts>>(new Dictionary<Guid, WorkflowSubjectFacts>()),
        };
    }

    private async Task<IReadOnlyDictionary<Guid, WorkflowSubjectFacts>> ReadAsync<TDocument>(
        Expression<Func<TDocument, bool>> selection,
        Func<TDocument, Guid> key,
        Func<TDocument, WorkflowSubjectFacts> facts,
        CancellationToken cancellationToken)
        where TDocument : class
    {
        var rows = await context.Set<TDocument>().AsNoTracking().Where(selection).ToListAsync(cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(key, facts);
    }

    /// <summary>Human resources and leave management keep two separate books of leave requests.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The facts of the requests found.</returns>
    private async Task<IReadOnlyDictionary<Guid, WorkflowSubjectFacts>> LeaveAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var found = new Dictionary<Guid, WorkflowSubjectFacts>(await ReadAsync<LeaveRequest>(
            d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.RequestNumber), cancellationToken).ConfigureAwait(false));
        var managed = await ReadAsync<LmLeaveRequest>(
            d => d.TenantId == tenantId && ids.Contains(d.Id), d => d.Id, d => new(d.RequestNumber), cancellationToken).ConfigureAwait(false);
        foreach (var (id, facts) in managed)
        {
            found[id] = facts;
        }

        return found;
    }
}
