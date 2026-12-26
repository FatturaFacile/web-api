// <copyright file="KpiDashboardsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.BoundedContext;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds the documents behind the KPI cockpits, all dated in the first quarter of 2026.</summary>
public static class KpiDashboardsTestSupport
{
    private static readonly string[] DebitTypes = ["asset", "expense", "cogs"];

    /// <summary>Seeds one company with figures of every cockpit.</summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="world">The company.</param>
    /// <returns>The customer.</returns>
    public static Task<Guid> SeedKpiFiguresAsync(this ApiFactory factory, CatalogWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return SeedAsync(factory, world);
    }

    private static async Task<Guid> SeedAsync(ApiFactory factory, CatalogWorld world)
    {
        await factory.UseAccountingCurrencyAsync(world.Tenant, "CHF");
        var customer = await factory.AddContactAsync(world.Tenant, "Kpi Customer SA");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            SeedLedger(ctx, world.Tenant);
            await ctx.SaveChangesAsync();
            SeedDocuments(ctx, world.Tenant, customer);
            SeedPeople(ctx, world.Tenant);
            return await ctx.SaveChangesAsync();
        });
        return customer;
    }

    private static void SeedLedger(ApplicationDbContext ctx, Guid tenant)
    {
        var period = ctx.Set<FiscalPeriod>().IgnoreQueryFilters().Where(p => p.TenantId == tenant).OrderBy(p => p.PeriodNumber).First();

        LedgerAccount Account(string code, string type, string? reportingClass = null)
        {
            var account = new LedgerAccount(code, "Kpi " + code, type, DebitTypes.Contains(type, StringComparer.Ordinal) ? "debit" : "credit");
            account.AssignTenant(tenant);
            account.SetReportingClass(reportingClass);
            _ = ctx.Set<LedgerAccount>().Add(account);
            return account;
        }

        var cash = Account("1000-K", "asset", ReportingClasses.Cash);
        var stock = Account("1200-K", "asset", ReportingClasses.Inventory);
        var debt = Account("2500-K", "liability", ReportingClasses.NonCurrentLiability);
        var revenue = Account("3000-K", "revenue");
        var cogs = Account("4000-K", "cogs");
        var rent = Account("6000-K", "expense");
        var depreciation = Account("6800-K", "expense", ReportingClasses.NonCashExpense);
        var number = 0;
        foreach (var (debit, credit, amount) in new[]
        {
            (cash, debt, 5000m), (cash, revenue, 1000m), (cogs, stock, 400m), (stock, cash, 900m), (rent, cash, 100m), (depreciation, stock, 50m),
        })
        {
            var date = new DateOnly(2026, 1, 15);
            var entry = new JournalEntry(period.Id, "KPI-" + (++number).ToString(System.Globalization.CultureInfo.InvariantCulture), date, date, "Kpi", "statutory", "general");
            entry.AssignTenant(tenant);
            entry.Post(DateTime.UtcNow, null);
            _ = ctx.Set<JournalEntry>().Add(entry);
            foreach (var (account, line, debited) in new[] { (debit, 1, true), (credit, 2, false) })
            {
                var journalLine = new JournalLine(entry.Id, date, line, account.Id, "Line", debited ? amount : 0m, debited ? 0m : amount, "CHF", 1m, null, null);
                journalLine.AssignTenant(tenant);
                _ = ctx.Set<JournalLine>().Add(journalLine);
            }
        }

        var year = ctx.Set<FiscalYear>().IgnoreQueryFilters().First(y => y.TenantId == tenant);
        var budget = new LedgerBudget(year.Id, "Kpi budget", 1);
        budget.AssignTenant(tenant);
        budget.Approve(DateTime.UtcNow, Guid.NewGuid());
        _ = ctx.Set<LedgerBudget>().Add(budget);
        var budgeted = new LedgerBudgetLine(budget.Id, revenue.Id, costCenterId: null, 1, 800m);
        budgeted.AssignTenant(tenant);
        _ = ctx.Set<LedgerBudgetLine>().Add(budgeted);
    }

    private static void SeedDocuments(ApplicationDbContext ctx, Guid tenant, Guid customer)
    {
        var day = new DateOnly(2026, 1, 20);
        var invoice = new Invoice(customer, "KPI-INV-1", InvoiceTypes.Standard, day, "CHF");
        invoice.AssignTenant(tenant);
        invoice.SetTotals(500m, 0m, 500m, 40m, 540m);
        _ = ctx.Set<Invoice>().Add(invoice);
        ctx.Entry(invoice).Property(i => i.Status).CurrentValue = "sent";
        ctx.Entry(invoice).Property(i => i.ReceivableAmount).CurrentValue = 540m;
        var item = new InvoiceItem(invoice.Id, "Kpi line", 1m, 500m, 8m);
        item.AssignTenant(tenant);
        item.SetAmounts(0m, 500m);
        _ = ctx.Set<InvoiceItem>().Add(item);

        var bill = new PassiveInvoice(customer, "KPI-BILL-1", day);
        bill.AssignTenant(tenant);
        bill.SetKind("TD01", "CHF");
        bill.SetAmounts(216m, 200m, 16m, 0m, 0m, 0m);
        _ = ctx.Set<PassiveInvoice>().Add(bill);

        var order = new SalesOrder(customer, "KPI-SO-1", day, "CHF");
        order.AssignTenant(tenant);
        _ = ctx.Set<SalesOrder>().Add(order);
        ctx.Entry(order).Property(o => o.Status).CurrentValue = SalesOrderStatus.Confirmed;
        ctx.Entry(order).Property(o => o.RequestedDeliveryDate).CurrentValue = new DateOnly(2026, 2, 1);
        var line = new SalesOrderItem(order.Id, "Kpi order line", 10m, 20m, 8m);
        line.AssignTenant(tenant);
        line.SetFulfillment(4m, 0m, 0m);
        _ = ctx.Set<SalesOrderItem>().Add(line);

        var production = new ManufacturingProductionOrder
        {
            OrderNumber = "KPI-MO-1",
            ItemId = Guid.NewGuid(),
            BomId = Guid.NewGuid(),
            TargetQuantity = 100m,
            CompletedQuantity = 90m,
            ScrappedQuantity = 9m,
            PlannedStartDate = new(2026, 1, 1),
            PlannedEndDate = new(2026, 1, 3),
            ActualStartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            ActualEndDate = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc),
        };
        production.AssignTenant(tenant);
        _ = ctx.Set<ManufacturingProductionOrder>().Add(production);

        foreach (var (code, stage, probability) in new[] { ("OPP-1", "qualified", 50m), ("OPP-2", "closed_won", 100m), ("OPP-3", "closed_lost", 0m) })
        {
            var opportunity = new SbcOpportunityForecast
            {
                OpportunityCode = code,
                Title = code,
                KanbanStage = stage,
                WinProbabilityPct = probability,
                GrossAmount = 1000m,
                Currency = "CHF",
                ForecastCategory = "pipeline",
                ExpectedCloseDate = new DateOnly(2026, 2, 10),
            };
            opportunity.AssignTenant(tenant);
            _ = ctx.Set<SbcOpportunityForecast>().Add(opportunity);
        }

        var bank = new BankAccount("Kpi Bank", "CH9300762011623852957");
        bank.AssignTenant(tenant);
        _ = ctx.Set<BankAccount>().Add(bank);
        ctx.Entry(bank).Property(a => a.Currency).CurrentValue = "CHF";
        var balance = new BankAccountBalance(bank.Id, day, 6000m, 6000m);
        balance.AssignTenant(tenant);
        _ = ctx.Set<BankAccountBalance>().Add(balance);
    }

    private static void SeedPeople(ApplicationDbContext ctx, Guid tenant)
    {
        var team = Guid.NewGuid();
        Employee Person(string number, DateOnly? left)
        {
            var person = new Employee
            {
                EmployeeNumber = number,
                FirstName = "Kpi",
                LastName = number,
                FullName = "Kpi " + number,
                WorkEmail = number + "@example.test",
                HireDate = new(2020, 1, 1),
                TerminationDate = left,
                FteRatio = 1m,
                TeamId = team,
            };
            person.AssignTenant(tenant);
            _ = ctx.Set<Employee>().Add(person);
            return person;
        }

        var stays = Person("K-1", left: null);
        _ = Person("K-2", new DateOnly(2026, 2, 28));

        var time = new Timesheet
        {
            EmployeeId = stays.Id,
            TimesheetNumber = "TS-1",
            WorkDate = new(2026, 1, 12),
            RegularHours = 8m,
            OvertimeHours = 2m,
            TotalHours = 10m,
            BillableHours = 7m,
            HourlyCostRate = 50m,
            TotalLaborCost = 500m,
            Status = TimesheetStatuses.Approved,
        };
        time.AssignTenant(tenant);
        _ = ctx.Set<Timesheet>().Add(time);

        var sick = new LeaveType { Code = "KPI-SICK", Name = "Sick", Category = "sick" };
        sick.AssignTenant(tenant);
        _ = ctx.Set<LeaveType>().Add(sick);
        var leave = new LeaveRequest
        {
            EmployeeId = stays.Id,
            LeaveTypeId = sick.Id,
            RequestNumber = "LR-1",
            StartDate = new(2026, 2, 2),
            EndDate = new(2026, 2, 3),
            TotalHours = 16m,
            Status = LeaveRequestStatuses.Approved,
        };
        leave.AssignTenant(tenant);
        _ = ctx.Set<LeaveRequest>().Add(leave);
    }
}
