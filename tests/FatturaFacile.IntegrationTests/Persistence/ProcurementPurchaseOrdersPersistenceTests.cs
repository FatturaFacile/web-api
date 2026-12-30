// <copyright file="ProcurementPurchaseOrdersPersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class ProcurementPurchaseOrdersPersistenceTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public async Task Entities_MapToTheExpectedTablesAndColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            var orders = ctx.Model.FindEntityType(typeof(PurchaseOrder))!;
            Assert.Equal("purchase_orders", orders.GetTableName());
            Assert.Equal("po_number", orders.FindProperty(nameof(PurchaseOrder.PoNumber))!.GetColumnName());
            Assert.Equal("expected_delivery_date", orders.FindProperty(nameof(PurchaseOrder.ExpectedDeliveryDate))!.GetColumnName());
            Assert.Equal("supplier_contract_id", orders.FindProperty(nameof(PurchaseOrder.SupplierContractId))!.GetColumnName());
            Assert.Equal("purchase_requisition_id", orders.FindProperty(nameof(PurchaseOrder.PurchaseRequisitionId))!.GetColumnName());
            Assert.Equal("budget_committed_amount", orders.FindProperty(nameof(PurchaseOrder.BudgetCommittedAmount))!.GetColumnName());
            Assert.Equal("is_locked", orders.FindProperty(nameof(PurchaseOrder.IsLocked))!.GetColumnName());
            Assert.Equal("shipping_address", orders.FindProperty(nameof(PurchaseOrder.ShippingAddress))!.GetColumnName());
            Assert.Equal("exchange_rate_source", orders.FindProperty(nameof(PurchaseOrder.ExchangeRateSource))!.GetColumnName());
            Assert.Equal("company_id", orders.FindProperty(nameof(PurchaseOrder.CompanyId))!.GetColumnName());
            var lines = ctx.Model.FindEntityType(typeof(PurchaseOrderLine))!;
            Assert.Equal("purchase_order_lines", lines.GetTableName());
            Assert.Equal("purchase_order_id", lines.FindProperty(nameof(PurchaseOrderLine.PurchaseOrderId))!.GetColumnName());
            Assert.Equal("supplier_contract_line_id", lines.FindProperty(nameof(PurchaseOrderLine.SupplierContractLineId))!.GetColumnName());
            Assert.Equal("quantity_ordered", lines.FindProperty(nameof(PurchaseOrderLine.QuantityOrdered))!.GetColumnName());
            Assert.Equal("discount_cascade", lines.FindProperty(nameof(PurchaseOrderLine.DiscountCascade))!.GetColumnName());
            Assert.Equal("line_net_amount", lines.FindProperty(nameof(PurchaseOrderLine.LineNetAmount))!.GetColumnName());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Orders_RoundTripTheProcurementColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, contact) = await SeedAsync(db);
        var approver = Guid.CreateVersion7();
        var branch = Guid.CreateVersion7();
        var department = Guid.CreateVersion7();
        var costCenter = Guid.CreateVersion7();
        var project = Guid.CreateVersion7();
        var submitted = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        var sentAt = new DateTime(2026, 3, 3, 11, 30, 0, DateTimeKind.Utc);
        var orderId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            // An agreement names the supplier profile, an order the contact
            var profile = await ctx.Set<Supplier>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(s => s.ContactId == contact);
            var agreement = new SupplierContract(profile.Id, "C-1", "Master", SupplierContractTypes.Framework, Day, Day.AddDays(300));
            agreement.AssignTenant(tenant);
            ctx.Set<SupplierContract>().Add(agreement);
            var order = new PurchaseOrder(contact, "PO-2026-0001", Day, "CHF");
            order.AssignTenant(tenant);
            order.MirrorPoNumber();
            order.SetOrderType(PurchaseOrderTypes.BlanketRelease);
            order.SetDeliveryDueDate(Day.AddDays(20));
            order.SetExchange(1.234567m, Day.AddDays(-1), "ecb");
            order.SetDimensions(branch, department, costCenter, project);
            order.SetCommercialTerms("NET30", "EXW", /*lang=json,strict*/ """{"city":"Zurich"}""");
            order.SetNotes("Rush");
            order.LinkSources(agreement.Id, purchaseRequisitionId: null);
            order.SetTotals(100m, 10m, 110m);
            order.MarkSubmitted(submitted);
            order.Approve(submitted, approver);
            order.MarkSent(sentAt);
            ctx.Set<PurchaseOrder>().Add(order);
            await ctx.SaveChangesAsync();
            orderId = order.Id;
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(o => o.Id == orderId);

            Assert.Equal(("PO-2026-0001", "PO-2026-0001", "blanket_release", "sent", "CHF"), (order.OrderNumber, order.PoNumber, order.OrderType, order.Status, order.Currency));
            Assert.Equal((Day.AddDays(20), Day.AddDays(20)), (order.DeliveryDueDate, order.ExpectedDeliveryDate));
            Assert.Equal((1.234567m, Day.AddDays(-1), "ecb"), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));
            Assert.Equal((branch, department, costCenter, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));
            Assert.Equal(("NET30", "EXW", /*lang=json,strict*/ """{"city":"Zurich"}""", "Rush"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress, order.Notes));
            Assert.Equal((100m, 10m, 110m, 100m, 10m, 110m), (order.TotalNet, order.TotalTax, order.TotalGross, order.NetAmount, order.TaxAmount, order.TotalAmount));
            Assert.Equal((false, submitted, submitted, approver, sentAt), (order.IsLocked, order.SubmittedAt, order.ApprovedAt, order.ApprovedBy, order.SentAt));
            Assert.NotNull(order.SupplierContractId);
            Assert.Equal((false, 0m, 0), (order.IsBudgetEncumbered, order.BudgetCommittedAmount, order.ReminderCount));
        });
    }

    [Fact]
    public async Task Orders_AwaitingApprovalAreStoredLocked()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, contact) = await SeedAsync(db);
        var orderId = await AddProcurementOrderAsync(db, tenant, contact, "PO-LOCK", configure: o => o.AwaitApproval());

        await db.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(o => o.Id == orderId);

            Assert.Equal(("pending_approval", true, "{}", 1m), (order.Status, order.IsLocked, order.ShippingAddress, order.ExchangeRate));
        });
    }

    [Fact]
    public async Task Lines_RoundTripTheirTermsWithTheDefaults()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, contact) = await SeedAsync(db);
        var orderId = await AddProcurementOrderAsync(db, tenant, contact, "PO-LINES");
        await db.InGlobalScopeAsync(async ctx =>
        {
            var line = new PurchaseOrderLine(orderId, 2, "Bolts", 5.5m);
            line.AssignTenant(tenant);
            line.SetExpectedDelivery(Day.AddDays(7));
            line.SetOrigin(Guid.CreateVersion7(), Guid.CreateVersion7(), salesOrderLineId: null, sourceLineId: null);
            line.ApplyTerms(new PurchaseOrderLineTerms
            {
                Uom = "BOX",
                BaseUom = "PCE",
                UomConversionFactor = 12m,
                QuantityBaseOrdered = 66m,
                DiscountCascade = """["10.0000","5.0000"]""",
                DiscountPercentEffective = 14.5m,
                UnitPrice = 1.2345m,
                ListUnitPrice = 1.5m,
                UnitWeight = 0.25m,
                TaxRate = 7.7m,
                LineNetAmount = 6.79m,
                LineTaxAmount = 0.52m,
                LineTotalAmount = 7.31m,
            });
            ctx.Set<PurchaseOrderLine>().Add(line);
            await ctx.SaveChangesAsync();
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var line = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(l => l.PurchaseOrderId == orderId);

            Assert.Equal((2, "Bolts", 5.5m, "BOX", "PCE", 12m, 66m), (line.LineNumber, line.Description, line.QuantityOrdered, line.Uom, line.BaseUom, line.UomConversionFactor, line.QuantityBaseOrdered));
            Assert.Equal(("""["10.0000","5.0000"]""", 14.5m, 1.2345m, 1.5m, 0.25m, 7.7m), (line.DiscountCascade, line.DiscountPercentEffective, line.UnitPrice, line.ListUnitPrice, line.UnitWeight, line.TaxRate));
            Assert.Equal((6.79m, 0.52m, 7.31m, Day.AddDays(7)), (line.LineNetAmount, line.LineTaxAmount, line.LineTotalAmount, line.ExpectedDeliveryDate));
            Assert.Equal((0m, 0m, 0m, false, true), (line.QuantityReceived, line.QuantityInvoiced, line.QuantityCancelled, line.IsClosed, line.ReceiptRequired));
            Assert.Equal(tenant, line.TenantId);
        });
    }

    [Fact]
    public async Task OrdersAndLines_AreStoredPerTenantAndSoftDeleted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, contactA) = await SeedAsync(db);
        var (tenantB, _) = await SeedAsync(db);
        var orderId = await AddProcurementOrderAsync(db, tenantA, contactA, "PO-TENANT");
        await db.InGlobalScopeAsync(async ctx =>
        {
            var line = new PurchaseOrderLine(orderId, 1, "Bolts", 1m);
            line.AssignTenant(tenantA);
            ctx.Set<PurchaseOrderLine>().Add(line);
            await ctx.SaveChangesAsync();
        });

        var visible = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.Set<PurchaseOrder>().CountAsync() + await ctx.Set<PurchaseOrderLine>().CountAsync());
        var hidden = await db.InTenantAsync(tenantB, async (ctx, _) => await ctx.Set<PurchaseOrder>().CountAsync() + await ctx.Set<PurchaseOrderLine>().CountAsync());
        var deleted = await db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            ctx.Set<PurchaseOrderLine>().Remove(await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().SingleAsync());
            ctx.Set<PurchaseOrder>().Remove(await ctx.Set<PurchaseOrder>().SingleAsync());
            await ctx.SaveChangesAsync();
            return (await ctx.Set<PurchaseOrder>().CountAsync(), await ctx.Set<PurchaseOrderLine>().CountAsync());
        });
        var kept = await db.InTenantAsync(tenantA, async (ctx, _) => (
            await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().CountAsync(o => o.Id == orderId && o.DeletedAt != null),
            await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().CountAsync(l => l.PurchaseOrderId == orderId && l.DeletedAt != null)));

        Assert.Equal(2, visible);
        Assert.Equal(0, hidden);
        Assert.Equal((0, 0), deleted);
        Assert.Equal((1, 1), kept);
    }

    [Fact]
    public async Task TenantStamping_AssignsTheActiveCompanyToANewOrder()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, contact) = await SeedAsync(db);
        var company = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx => company = (await TestData.AddCompanyAsync(ctx, tenant, "C1")).Id);

        var order = await db.InTenantAsync(tenant, async (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(company, null);
            var created = new PurchaseOrder(contact, "PO-STAMP", Day, "EUR");
            ctx.Set<PurchaseOrder>().Add(created);
            await ctx.SaveChangesAsync();
            return created;
        });

        Assert.Equal((tenant, company), (order.TenantId, order.CompanyId));
    }

    [Fact]
    public async Task CompanyFilter_RestrictsTheOrdersToTheActiveOrAllowedCompaniesAndKeepsSharedOnes()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, contact) = await SeedAsync(db);
        var companyA = Guid.Empty;
        var companyB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            companyA = (await TestData.AddCompanyAsync(ctx, tenant, "CA")).Id;
            companyB = (await TestData.AddCompanyAsync(ctx, tenant, "CB")).Id;
        });
        _ = await AddProcurementOrderAsync(db, tenant, contact, "PO-A", configure: o => o.AssignCompany(companyA));
        _ = await AddProcurementOrderAsync(db, tenant, contact, "PO-B", configure: o => o.AssignCompany(companyB));
        _ = await AddProcurementOrderAsync(db, tenant, contact, "PO-SHARED");

        var unscoped = await db.InTenantAsync(tenant, (ctx, _) => ctx.Set<PurchaseOrder>().CountAsync());
        var active = await db.InTenantAsync(tenant, (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(companyA, null);
            return ctx.Set<PurchaseOrder>().OrderBy(o => o.OrderNumber).Select(o => o.OrderNumber).ToListAsync();
        });
        var allowed = await db.InTenantAsync(tenant, (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(null, [companyB]);
            return ctx.Set<PurchaseOrder>().OrderBy(o => o.OrderNumber).Select(o => o.OrderNumber).ToListAsync();
        });
        var ignored = await db.InTenantAsync(tenant, (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(companyA, null);
            return ctx.Set<PurchaseOrder>().IgnoreQueryFilters([QueryFilterNames.Company]).CountAsync();
        });

        Assert.Equal(3, unscoped);
        Assert.Equal(["PO-A", "PO-SHARED"], active);
        Assert.Equal(["PO-B", "PO-SHARED"], allowed);
        Assert.Equal(3, ignored);
    }

    private static async Task<(Guid Tenant, Guid Contact)> SeedAsync(SqliteTestDatabase db)
    {
        var tenant = Guid.Empty;
        var contact = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx, "Tenant " + Guid.NewGuid().ToString("N")[..8])).Id;
            var supplier = new Contact(ContactTypes.Supplier, "CH");
            supplier.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
            supplier.AssignTenant(tenant);
            ctx.Contacts.Add(supplier);
            var profile = new Supplier(supplier.Id, "S-1", "Acme");
            profile.AssignTenant(tenant);
            ctx.Set<Supplier>().Add(profile);
            await ctx.SaveChangesAsync();
            contact = supplier.Id;
        });
        return (tenant, contact);
    }

    private static async Task<Guid> AddProcurementOrderAsync(SqliteTestDatabase db, Guid tenant, Guid contact, string number, Action<PurchaseOrder>? configure = null)
    {
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var order = new PurchaseOrder(contact, number, Day, "EUR");
            order.AssignTenant(tenant);
            configure?.Invoke(order);
            ctx.Set<PurchaseOrder>().Add(order);
            await ctx.SaveChangesAsync();
            id = order.Id;
        });
        return id;
    }
}
