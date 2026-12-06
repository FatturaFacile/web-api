// <copyright file="ProcurementRequisitionsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds requisitions and reads their state (and the documents created from them) for the requisition tests.
/// </summary>
public static class ProcurementRequisitionsTestSupport
{
    public const string V1 = ProcurementTestSupport.Root + "/purchase-requisitions";

    public const string Legacy = ProcurementTestSupport.Root + "/requisitions";

    public static object Draft(string title = "Laptops", decimal price = 50m, decimal quantity = 2m) => new
    {
        title,
        urgency = "normal",
        lines = new[] { new { item_type = "free_text", description = title + " line", quantity, unit_of_measure = "PCS", estimated_unit_price = price } },
    };

    public static object LegacyDraft(string title = "Legacy", decimal price = 25m, decimal quantity = 4m) => new
    {
        title,
        urgency = "medium",
        required_by_date = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
        lines = new[] { new { description = title + " line", quantity_requested = quantity, uom = "PCS", estimated_unit_price = price } },
    };

    /// <summary>
    /// Seeds a requisition with identical lines, moved to the status through the domain transitions.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="status">The status: draft, pending_approval, approved, rejected, cancelled, partially_converted, converted or budget_exceeded_blocked.</param>
    /// <param name="seed">The content of the requisition (the defaults when omitted).</param>
    /// <returns>The requisition.</returns>
    public static Task<Guid> AddRequisitionAsync(this ApiFactory factory, Guid tenantId, string status = RequisitionStatuses.Draft, RequisitionSeed? seed = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddRequisitionCoreAsync(factory, tenantId, status, seed ?? new RequisitionSeed());
    }

    /// <summary>
    /// Creates a requisition through the API (the authenticated user becomes its requester).
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The request body.</param>
    /// <param name="path">The collection route.</param>
    /// <returns>The requisition identifier.</returns>
    public static Task<Guid> CreateRequisitionAsync(this HttpClient client, object body, string path = V1)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateRequisitionCoreAsync(client, body, path);
    }

    /// <summary>
    /// Adds a user with a role to a tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="role">The tenant role.</param>
    /// <param name="permissions">The explicit permissions of the membership.</param>
    /// <returns>The identifier and the e-mail address of the user.</returns>
    public static Task<(Guid Id, string Email)> AddRoleUserAsync(this ApiFactory factory, Guid tenantId, string role, params string[] permissions)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"req-{role}-{Guid.NewGuid().ToString("N")[..8]}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: tenantId);
            await TestData.AddMembershipAsync(ctx, tenantId, user.Id, role, permissions);
            return (user.Id, email);
        });
    }

    public static Task<(string Status, bool IsLocked, decimal Total, DateTime? ConvertedAt, int? Level, bool Exists)> RequisitionStateAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<PurchaseRequisition>().IgnoreQueryFilters().SingleAsync(r => r.Id == id);
            return (row.Status, row.IsLocked, row.TotalEstimatedAmount, row.ConvertedAt, row.CurrentApprovalLevel, row.DeletedAt == null);
        });
    }

    public static Task<(Guid Id, decimal Quantity, decimal Converted, decimal Ordered, decimal Quoted, string Status)[]> RequisitionLinesAsync(this ApiFactory factory, Guid requisitionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<PurchaseRequisitionLine>().IgnoreQueryFilters().Where(l => l.PurchaseRequisitionId == requisitionId).OrderBy(l => l.LineNumber).ToListAsync();
            return rows.Select(l => (l.Id, l.Quantity, l.ConvertedQuantity, l.QuantityOrdered, l.QuantityQuoted, l.ConversionStatus)).ToArray();
        });
    }

    public static Task<Guid[]> RequisitionLineIdsAsync(this ApiFactory factory, Guid requisitionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var ids = await ctx.Set<PurchaseRequisitionLine>().IgnoreQueryFilters().Where(l => l.PurchaseRequisitionId == requisitionId).OrderBy(l => l.LineNumber).Select(l => l.Id).ToListAsync();
            return ids.ToArray();
        });
    }

    public static Task<int> ApprovalLogCountAsync(this ApiFactory factory, Guid requisitionId, string action)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<RequisitionApprovalLog>().IgnoreQueryFilters().CountAsync(l => l.PurchaseRequisitionId == requisitionId && l.Action == action));
    }

    public static Task<(Guid Id, string Number, string Status, int Lines, decimal Total)[]> OrdersOfRequisitionAsync(this ApiFactory factory, Guid requisitionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var orders = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().Where(o => o.PurchaseRequisitionId == requisitionId).ToListAsync();
            var result = new List<(Guid, string, string, int, decimal)>();
            foreach (var order in orders)
            {
                var lines = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().CountAsync(l => l.PurchaseOrderId == order.Id);
                result.Add((order.Id, order.OrderNumber, order.Status, lines, order.TotalAmount));
            }

            return result.ToArray();
        });
    }

    public static Task<int> OrderCountAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PurchaseOrder>().IgnoreQueryFilters().CountAsync(o => o.TenantId == tenantId));
    }

    public static Task<(string Number, string Status, int Lines, int Invitations)[]> RfqsOfTenantAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rfqs = await ctx.Set<Rfq>().IgnoreQueryFilters().Where(r => r.TenantId == tenantId).ToListAsync();
            var result = new List<(string, string, int, int)>();
            foreach (var rfq in rfqs)
            {
                var lines = await ctx.Set<RfqLine>().IgnoreQueryFilters().CountAsync(l => l.RfqId == rfq.Id);
                var invitations = await ctx.Set<RfqInvitation>().IgnoreQueryFilters().CountAsync(i => i.RfqId == rfq.Id);
                result.Add((rfq.RfqNumber, rfq.Status, lines, invitations));
            }

            return result.ToArray();
        });
    }

    public static Task<int> LinkCountAsync(this ApiFactory factory, Guid requisitionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<RequisitionDocumentLink>().IgnoreQueryFilters().CountAsync(l => l.PurchaseRequisitionId == requisitionId));
    }

    /// <summary>
    /// Builds the body of a conversion.
    /// </summary>
    /// <param name="target">The target type.</param>
    /// <param name="supplier">The supplier of an order.</param>
    /// <param name="items">The lines to convert: requisition line and quantity.</param>
    /// <returns>The JSON body.</returns>
    public static object ConvertBody(string target, Guid? supplier, params (Guid Line, decimal Quantity)[] items) => new
    {
        target_type = target,
        supplier_id = supplier,
        items = items.Select(i => new { requisition_line_id = i.Line, quantity = i.Quantity }).ToArray(),
    };

    private static async Task<Guid> CreateRequisitionCoreAsync(HttpClient client, object body, string path)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReadJsonAsync()).GetProperty("data").Id());
    }

    private static Task<Guid> AddRequisitionCoreAsync(ApiFactory factory, Guid tenantId, string status, RequisitionSeed seed) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var requisition = new PurchaseRequisition("PR-SEED-" + Guid.NewGuid().ToString("N")[..8], seed.Requester ?? Guid.NewGuid());
            requisition.AssignTenant(tenantId);
            requisition.Revise(new RequisitionHeader("Seed " + status, null, seed.CostCenter, seed.Project, seed.Urgency, new DateOnly(2030, 1, 31), null, seed.Currency, null));
            var total = 0m;
            for (var index = 0; index < seed.LineCount; index++)
            {
                var line = new PurchaseRequisitionLine(requisition.Id, index + 1, seed.Description, seed.Quantity);
                line.AssignTenant(tenantId);
                var lineTotal = decimal.Round(seed.Quantity * seed.Price, 2, MidpointRounding.AwayFromZero);
                line.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, null, null, null, "PCS", seed.Price, lineTotal, null, null));
                ctx.Set<PurchaseRequisitionLine>().Add(line);
                total += lineTotal;
            }

            requisition.SetTotal(total);
            MoveTo(requisition, status);
            seed.Configure?.Invoke(requisition);
            ctx.Set<PurchaseRequisition>().Add(requisition);
            await ctx.SaveChangesAsync();
            return requisition.Id;
        });

    private static void MoveTo(PurchaseRequisition requisition, string status)
    {
        var now = DateTime.UtcNow;
        switch (status)
        {
            case RequisitionStatuses.Draft:
                break;
            case RequisitionStatuses.PendingApproval:
                var chain = RequisitionApprovalChain.Resolve(requisition.TotalEstimatedAmount);
                requisition.StartApproval(RequisitionApprovalChain.Serialize(chain), chain[0].Level, now);
                break;
            case RequisitionStatuses.Approved:
                requisition.Approve(now);
                break;
            case RequisitionStatuses.Rejected:
                requisition.Reject(now, "Seed rejection");
                break;
            case RequisitionStatuses.Cancelled:
                requisition.Cancel(now);
                break;
            case RequisitionStatuses.BudgetExceededBlocked:
                requisition.BlockForBudget();
                break;
            default:
                requisition.SetFlowStatus(status, now, locked: true);
                break;
        }
    }
}
