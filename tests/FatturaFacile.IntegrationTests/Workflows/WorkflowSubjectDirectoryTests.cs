// <copyright file="WorkflowSubjectDirectoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Workflows;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project = FatturaFacile.Domain.Entities.Project;
using Quote = FatturaFacile.Domain.Sales.Quote;

namespace FatturaFacile.IntegrationTests.Workflows;

/// <summary>
/// The documents a workflow can run on: what is read for each subject type, in the current tenant only.
/// </summary>
public sealed class WorkflowSubjectDirectoryTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public async Task EachSubjectType_ReportsTheFactsOfItsDocuments()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        // The documents stand alone here: their employees, suppliers and projects are not needed.
        await db.InGlobalScopeAsync(async ctx => _ = await ctx.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = OFF;"));
        var dms = new DmsDocument { Title = "Contract" };
        var expense = new ExpenseReport { ReportNumber = "EXP-1", TotalAmount = 12.5m, Currency = "CHF", PeriodStart = Day, PeriodEnd = Day };
        var adjustment = new InventoryAdjustment(Guid.NewGuid(), "ADJ-1", "count", createdByUserId: null);
        var leave = new LeaveRequest { RequestNumber = "LR-1", StartDate = Day, EndDate = Day };
        var managedLeave = new LmLeaveRequest { RequestNumber = "LM-1", StartDate = Day, EndDate = Day };
        var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", Day);
        var project = new Project { TenantId = Tenant, ProjectCode = "P1", Name = "Bridge", PlannedCost = 100m };
        var budget = new PrjBudget { ProjectId = project.Id };
        var change = new PrjChangeOrder { ProjectId = project.Id, OrderNumber = "CO-1", CostImpactAmount = 5m };
        var cost = new PrjCostEntry { ProjectId = project.Id, CostCategory = "labour", TotalCost = 7m, IncurredDate = Day };
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", Day, "EUR");
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());
        var quote = new Quote(Guid.NewGuid(), "Q-1", Day, "CHF");
        await db.InTenantAsync(Tenant, async (ctx, _) =>
        {
            ctx.AddRange(dms, expense, adjustment, leave, managedLeave, invoice, project, budget, change, cost, order, requisition, quote);
            return await ctx.SaveChangesAsync();
        });

        var expected = new (string Type, Guid Id, WorkflowSubjectFacts Facts)[]
        {
            ("dms_document", dms.Id, new("Contract")),
            ("expense_report", expense.Id, new("EXP-1", 12.5m, "CHF")),
            ("inventory_adjustment", adjustment.Id, new("ADJ-1", 0m)),
            ("leave_request", leave.Id, new("LR-1")),
            ("leave_request", managedLeave.Id, new("LM-1")),
            ("passive_invoice", invoice.Id, new("INV-1", 0m, "EUR")),
            ("project", project.Id, new("P1 Bridge", 100m)),
            ("project_budget", budget.Id, new(budget.Id.ToString())),
            ("project_change_order", change.Id, new("CO-1", 5m)),
            ("project_cost_entry", cost.Id, new("labour", 7m)),
            ("purchase_order", order.Id, new("PO-1", 0m, "EUR")),
            ("purchase_requisition", requisition.Id, new("PR-1", 0m, "EUR")),
            ("sales_quote", quote.Id, new("Q-1", 0m, "CHF")),
        };

        foreach (var (type, id, facts) in expected)
        {
            var found = await db.InTenantAsync(Tenant, (_, services) => Directory(services).LookupAsync(type, [id, Guid.NewGuid()], default));

            Assert.True(found.ContainsKey(id), type);
            Assert.Equal(facts, Assert.Single(found).Value);
        }
    }

    [Fact]
    public async Task UnknownTypesAndOtherTenants_FindNothing()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var document = new DmsDocument { Title = "Private" };
        await db.InTenantAsync(Tenant, async (ctx, _) =>
        {
            ctx.Add(document);
            return await ctx.SaveChangesAsync();
        });

        foreach (var tenant in new Guid?[] { Guid.NewGuid(), null })
        {
            var projects = await db.InTenantAsync(tenant, (_, services) => Directory(services).LookupAsync("project", [document.Id], default));
            var documents = await db.InTenantAsync(tenant, (_, services) => Directory(services).LookupAsync("dms_document", [document.Id], default));
            var leaves = await db.InTenantAsync(tenant, (_, services) => Directory(services).LookupAsync("leave_request", [document.Id], default));

            Assert.Empty(projects);
            Assert.Empty(documents);
            Assert.Empty(leaves);
        }

        var unknown = await db.InTenantAsync(Tenant, (_, services) => Directory(services).LookupAsync("unheard_of", [document.Id], default));
        Assert.Empty(unknown);
    }

    [Fact]
    public async Task Handles_KnowsItsSubjectTypes_AndLookupRequiresIds()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        await db.InTenantAsync(Tenant, async (_, services) =>
        {
            var directory = Directory(services);
            Assert.True(directory.Handles("sales_quote"));
            Assert.False(directory.Handles("Sales_Quote"));
            await Assert.ThrowsAsync<ArgumentNullException>(() => directory.LookupAsync("project", null!, default));
            return true;
        });
    }

    private static EfWorkflowSubjectDirectory Directory(IServiceProvider services) =>
        new(services.GetRequiredService<ApplicationDbContext>(), services.GetRequiredService<ITenantProvider>());
}
