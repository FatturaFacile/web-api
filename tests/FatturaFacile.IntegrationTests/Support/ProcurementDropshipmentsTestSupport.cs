// <copyright file="ProcurementDropshipmentsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the dropship sales orders and dropshipments of a tenant and reads their state; used by the dropshipment tests.
/// </summary>
public static class ProcurementDropshipmentsTestSupport
{
    public const string DropshipmentsRoot = ProcurementTestSupport.Root + "/dropshipments";

    /// <summary>
    /// Adds a sales order of a customer in the given country, with one item per quantity.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="dropship">Whether the order is a dropship order.</param>
    /// <param name="customerCountry">The country of the customer.</param>
    /// <param name="quantities">The quantity of each item.</param>
    /// <returns>The order and its items.</returns>
    public static Task<(Guid OrderId, Guid[] ItemIds)> AddDropshipSalesOrderAsync(this ApiFactory factory, Guid tenantId, bool dropship = true, string customerCountry = "IT", params decimal[] quantities)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDropshipSalesOrderCoreAsync(factory, tenantId, dropship, customerCountry, quantities);
    }

    /// <summary>
    /// Adds a dropshipment with its supplier order (one line of ten pieces) and the sales order it fulfils.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="status">The status of the supplier order.</param>
    /// <param name="recipientCountry">The country of the final customer.</param>
    /// <param name="withSalesOrder">Whether a sales order is linked.</param>
    /// <returns>The dropshipment, its supplier order and the sales order.</returns>
    public static Task<(Guid Id, Guid OrderId, Guid? SalesOrderId)> AddDropshipmentAsync(this ApiFactory factory, Guid tenantId, string status = PurchaseOrderStatus.Sent, string recipientCountry = "IT", bool withSalesOrder = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDropshipmentCoreAsync(factory, tenantId, status, recipientCountry, withSalesOrder);
    }

    /// <summary>
    /// Adds a user with a role (and no module restriction) to the tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="role">The role.</param>
    /// <returns>The e-mail address of the user.</returns>
    public static Task<string> AddDropshipRoleUserAsync(this ApiFactory factory, Guid tenantId, string role)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"{role}-{Guid.NewGuid().ToString("N")[..8]}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, role);
            return email;
        });
    }

    /// <summary>
    /// Reads the state of a dropshipment.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="id">The dropshipment.</param>
    /// <returns>The status, the transport document number, the VAT scheme and its source.</returns>
    public static Task<(string Status, string? DdtNumber, string? VatScheme, string VatSource)> DropshipmentStateAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<PurchaseOrderDropship>().IgnoreQueryFilters().SingleAsync(d => d.Id == id);
            return (row.Status, row.DdtNumber, row.VatScheme, row.VatSchemeSource);
        });
    }

    /// <summary>
    /// Counts the dropshipments of a supplier order and the movements of the virtual stock of a dropshipment.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="id">The dropshipment.</param>
    /// <returns>The number of movements.</returns>
    public static Task<int> MovementCountAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PurchaseOrderVirtualStockMovement>().IgnoreQueryFilters().CountAsync(m => m.DropshipId == id));
    }

    /// <summary>
    /// Counts the dropshipments of a sales order.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="salesOrderId">The sales order.</param>
    /// <returns>The number of dropshipments.</returns>
    public static Task<int> DropshipmentCountAsync(this ApiFactory factory, Guid salesOrderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PurchaseOrderDropship>().IgnoreQueryFilters().CountAsync(d => d.SalesOrderId == salesOrderId));
    }

    /// <summary>
    /// Builds the body that creates a dropshipment of the given items.
    /// </summary>
    /// <param name="salesOrder">The sales order.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="items">The items to order.</param>
    /// <param name="country">The country of the final customer.</param>
    /// <returns>The request body.</returns>
    public static object CreateBody(Guid salesOrder, Guid supplier, Guid[] items, string country = "CH")
    {
        ArgumentNullException.ThrowIfNull(items);
        return new
        {
            sales_order_id = salesOrder,
            supplier_id = supplier,
            currency = "EUR",
            delivery_address = new { name = "Final Customer", street = "Via Roma", postal_code = "6900", city = "Lugano", country_code = country },
            lines = items.Select(item => new { sales_order_item_id = item, unit_price = 10m }).ToArray(),
        };
    }

    private static async Task<(Guid OrderId, Guid[] ItemIds)> AddDropshipSalesOrderCoreAsync(ApiFactory factory, Guid tenantId, bool dropship, string customerCountry, decimal[] quantities)
    {
        var customer = await factory.AddContactAsync(tenantId, "Dropship customer " + Guid.NewGuid().ToString("N")[..6], country: customerCountry);
        var rows = quantities.Length == 0 ? [5m] : quantities;
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow), "EUR");
            order.AssignTenant(tenantId);
            if (dropship)
            {
                order.MarkDropship();
            }

            ctx.Set<SalesOrder>().Add(order);
            var items = new List<SalesOrderItem>();
            for (var index = 0; index < rows.Length; index++)
            {
                var item = new SalesOrderItem(order.Id, "Widget " + index.ToString(System.Globalization.CultureInfo.InvariantCulture), rows[index], 20m, 22m);
                item.AssignTenant(tenantId);
                item.SetPosition(index);
                ctx.Set<SalesOrderItem>().Add(item);
                items.Add(item);
            }

            await ctx.SaveChangesAsync();
            return (order.Id, items.Select(i => i.Id).ToArray());
        });
    }

    private static async Task<(Guid Id, Guid OrderId, Guid? SalesOrderId)> AddDropshipmentCoreAsync(ApiFactory factory, Guid tenantId, string status, string recipientCountry, bool withSalesOrder)
    {
        var supplier = await factory.AddSupplierAsync(tenantId, "DRP-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddProcurementOrderAsync(tenantId, supplier, status);
        Guid? salesOrder = withSalesOrder ? (await factory.AddDropshipSalesOrderAsync(tenantId, customerCountry: recipientCountry)).OrderId : null;
        var id = await factory.InGlobalScopeAsync(async ctx =>
        {
            var dropship = new PurchaseOrderDropship(order, salesOrder, "Final Customer", "Via Roma", "00100", "Rome", recipientCountry);
            dropship.AssignTenant(tenantId);
            // The world tenant and its supplier are Swiss: the same decision the API would take
            dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("CH", "CH", recipientCountry, recipientCountry), DropshipVatSchemes.SourceAuto);
            ctx.Set<PurchaseOrderDropship>().Add(dropship);
            await ctx.SaveChangesAsync();
            return dropship.Id;
        });
        return (id, order, salesOrder);
    }
}
