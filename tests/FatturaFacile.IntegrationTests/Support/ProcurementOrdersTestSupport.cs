// <copyright file="ProcurementOrdersTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Reflection;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the purchase orders of the procurement tests.
/// </summary>
public static class ProcurementOrdersTestSupport
{
    public const string OrdersRoot = ProcurementTestSupport.Root + "/purchase-orders";

    /// <summary>
    /// Builds the body of a valid order: one line of the given quantity and price with a 10 percent tax.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="quantity">The quantity of the line.</param>
    /// <param name="unitPrice">The unit price of the line.</param>
    /// <returns>The JSON body.</returns>
    public static object ValidOrderBody(Guid supplierId, decimal quantity = 10m, decimal unitPrice = 10m) => new
    {
        supplier_id = supplierId,
        order_date = ProcurementAgreementsTestSupport.DateText(0),
        expected_delivery_date = ProcurementAgreementsTestSupport.DateText(10),
        lines = new[] { new { description = "Bolts", quantity_ordered = quantity, unit_price = unitPrice, tax_rate = 10m } },
    };

    /// <summary>
    /// Seeds an order directly: net 100, tax 10 and total 110 with one line of 10 pieces at 10 (no line and no total when
    /// <paramref name="withLine"/> is false), moved to the status through the domain transitions.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant of the order.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="status">The status: draft, pending_approval, approved, sent, confirmed, rejected, closed or cancelled.</param>
    /// <param name="expectedOffset">The delivery date of the order and of its line, in days from today.</param>
    /// <param name="withLine">Whether the order has a line and a total.</param>
    /// <param name="configure">Changes the order before it is saved.</param>
    /// <returns>The order.</returns>
    public static Task<Guid> AddProcurementOrderAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, string status = PurchaseOrderStatus.Draft, int expectedOffset = 10, bool withLine = true, Action<PurchaseOrder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var order = new PurchaseOrder(supplierId, "PO-SEED-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
            order.AssignTenant(tenantId);
            order.MirrorPoNumber();
            order.SetDeliveryDueDate(today.AddDays(expectedOffset));
            if (withLine)
            {
                order.SetTotals(100m, 10m, 110m);
            }

            MoveTo(order, status);
            configure?.Invoke(order);
            ctx.Set<PurchaseOrder>().Add(order);
            if (withLine)
            {
                var line = new PurchaseOrderLine(order.Id, 1, "Seed line", 10m);
                line.AssignTenant(tenantId);
                line.SetExpectedDelivery(today.AddDays(expectedOffset));
                line.ApplyTerms(new PurchaseOrderLineTerms
                {
                    Uom = "PCE",
                    BaseUom = "PCE",
                    UomConversionFactor = 1m,
                    QuantityBaseOrdered = 10m,
                    UnitPrice = 10m,
                    TaxRate = 10m,
                    LineNetAmount = 100m,
                    LineTaxAmount = 10m,
                    LineTotalAmount = 110m,
                });
                ctx.Set<PurchaseOrderLine>().Add(line);
            }

            await ctx.SaveChangesAsync();
            return order.Id;
        });
    }

    /// <summary>
    /// Creates an order through the API (the authenticated user becomes its creator) and returns its identifier.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The request body.</param>
    /// <returns>The order identifier.</returns>
    public static Task<Guid> CreateProcurementOrderAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateOrderCoreAsync(client, body);
    }

    /// <summary>
    /// Adds a second owner to the tenant: the four-eyes rule needs an approver other than the creator of the order.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The identifier and the e-mail address of the approver.</returns>
    public static Task<(Guid Id, string Email)> AddApproverAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"approver-{Guid.NewGuid().ToString("N")[..8]}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: tenantId);
            await TestData.AddMembershipAsync(ctx, tenantId, user.Id, TenantRoles.Owner);
            return (user.Id, email);
        });
    }

    /// <summary>
    /// Writes a member of an entity behind its private setter (or read-only property), for the states no endpoint reaches.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="factory">The factory.</param>
    /// <param name="id">The entity.</param>
    /// <param name="member">The property name.</param>
    /// <param name="value">The new value, boxed as the exact type of the property.</param>
    /// <returns>A task that completes when the change is saved.</returns>
    public static Task ForceAsync<T>(this ApiFactory factory, Guid id, string member, object? value)
        where T : BaseEnterpriseEntity
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var entity = await ctx.Set<T>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(e => e.Id == id);
            BackingField(typeof(T), member).SetValue(entity, value);
            await ctx.SaveChangesAsync();
            return 0;
        });
    }

    public static Task<(string Status, bool IsLocked, decimal Total, Guid? CreatedBy)> OrderStateAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().SingleAsync(o => o.Id == orderId);
            return (order.Status, order.IsLocked, order.TotalAmount, order.CreatedBy);
        });
    }

    public static Task<bool> OrderExistsAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PurchaseOrder>().IgnoreQueryFilters().AnyAsync(o => o.Id == orderId && o.DeletedAt == null));
    }

    public static Task<(int Number, string Description, decimal Quantity, decimal Net)[]> OrderLinesAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(l => l.PurchaseOrderId == orderId).OrderBy(l => l.LineNumber).ToListAsync();
            return rows.Select(l => (l.LineNumber, l.Description, l.QuantityOrdered, l.LineNetAmount)).ToArray();
        });
    }

    public static Task<int> DeletedLineCountAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().CountAsync(l => l.PurchaseOrderId == orderId && l.DeletedAt != null));
    }

    public static Task<Guid[]> LineIdsAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var ids = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(l => l.PurchaseOrderId == orderId).OrderBy(l => l.LineNumber).Select(l => l.Id).ToListAsync();
            return ids.ToArray();
        });
    }

    /// <summary>
    /// Reads the keys of the "errors" object of a problem response, in alphabetical order.
    /// </summary>
    /// <param name="response">The problem response.</param>
    /// <returns>The field names.</returns>
    public static Task<string[]> ErrorKeysAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ErrorKeysCoreAsync(response);
    }

    private static void MoveTo(PurchaseOrder order, string status)
    {
        switch (status)
        {
            case PurchaseOrderStatus.Draft:
                break;
            case PurchaseOrderStatus.PendingApproval:
                order.AwaitApproval();
                break;
            case PurchaseOrderStatus.Approved:
                order.Approve(DateTime.UtcNow, approver: null);
                break;
            case PurchaseOrderStatus.Sent:
                order.MarkSent(DateTime.UtcNow);
                break;
            case PurchaseOrderStatus.Confirmed:
                order.MarkSent(DateTime.UtcNow);
                order.ChangeStatus(PurchaseOrderStatus.Confirmed);
                break;
            case PurchaseOrderStatus.Rejected:
                order.AwaitApproval();
                order.Reject();
                break;
            case PurchaseOrderStatus.Closed:
                order.Approve(DateTime.UtcNow, approver: null);
                order.ChangeStatus(PurchaseOrderStatus.Closed);
                break;
            case PurchaseOrderStatus.Cancelled:
                order.Cancel();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(status), status, "The status cannot be seeded.");
        }
    }

    private static FieldInfo BackingField(Type type, string member)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            var field = current.GetField($"<{member}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field is not null)
            {
                return field;
            }
        }

        throw new InvalidOperationException($"{type.Name} has no auto-property {member}.");
    }

    private static async Task<string[]> ErrorKeysCoreAsync(HttpResponseMessage response)
    {
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        return [.. errors.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal)];
    }

    private static async Task<Guid> CreateOrderCoreAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(OrdersRoot, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReadJsonAsync()).GetProperty("data").Id());
    }
}
