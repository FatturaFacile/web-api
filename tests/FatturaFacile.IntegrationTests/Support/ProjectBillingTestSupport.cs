// <copyright file="ProjectBillingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Shared helpers of the project billing HTTP tests.</summary>
public static class ProjectBillingTestSupport
{
    /// <summary>The root of the project routes.</summary>
    public const string Projects = "/api/v1/projects";

    /// <summary>Creates a project of a customer (the supplier contact of the world stands for it).</summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The world.</param>
    /// <param name="number">The project number.</param>
    /// <param name="contractValue">The contract value of the project.</param>
    /// <returns>The project.</returns>
    public static Task<Guid> CreateProjectAsync(this HttpClient client, PurchasesWorld world, string number, decimal contractValue = 1000m)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(world);
        return CreateProjectCoreAsync(client, world, number, contractValue);
    }

    /// <summary>Reads the data of a successful response.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The data.</returns>
    public static Task<JsonElement> PayloadAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return PayloadCoreAsync(response);
    }

    /// <summary>Reads the code of a failed response.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The code.</returns>
    public static Task<string?> CodeAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return CodeCoreAsync(response);
    }

    /// <summary>Saves the billing contract of a project and returns the response.</summary>
    /// <param name="client">The client.</param>
    /// <param name="project">The project.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PutContractAsync(this HttpClient client, Guid project, object body) =>
        client.PutAsJsonAsync($"{Projects}/{project}/billing-contract", body);

    /// <summary>Moves the billing contract of a project to a status and returns the response.</summary>
    /// <param name="client">The client.</param>
    /// <param name="project">The project.</param>
    /// <param name="status">The status.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> SetStatusAsync(this HttpClient client, Guid project, string status) =>
        client.PostAsJsonAsync($"{Projects}/{project}/billing-contract/status", new { billing_status = status });

    /// <summary>Creates an active billing contract.</summary>
    /// <param name="client">The client.</param>
    /// <param name="project">The project.</param>
    /// <param name="body">The terms of the contract.</param>
    /// <returns>The active contract.</returns>
    public static Task<JsonElement> ActivateContractAsync(this HttpClient client, Guid project, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ActivateContractCoreAsync(client, project, body);
    }

    /// <summary>Seeds hours that wait in the billing queue.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="project">The project.</param>
    /// <param name="date">The day worked.</param>
    /// <param name="hours">The hours.</param>
    /// <param name="rate">The charge rate.</param>
    /// <param name="billable">Whether the hours are billable.</param>
    /// <param name="billingStatus">The billing status.</param>
    /// <returns>The entry.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A seeding helper with optional columns.")]
    public static Task<Guid> AddQueuedHoursAsync(this ApiFactory factory, PurchasesWorld world, Guid project, string date, decimal hours, decimal rate, bool billable = true, string billingStatus = PrjTimesheetVocabulary.ReadyToBill)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async db =>
        {
            var company = (await db.Set<PrjProject>().IgnoreQueryFilters().SingleAsync(p => p.Id == project)).CompanyId;
            var entry = new PrjTimeEntry
            {
                ProjectId = project,
                UserId = world.Owner,
                WorkDate = DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                HoursWorked = hours,
                IsBillable = billable,
                ChargeRate = rate,
                TotalCharge = hours * rate,
                Status = PrjTimesheetVocabulary.EntryApproved,
                BillingStatus = billingStatus,
            };
            Track(entry, world.Tenant, company);
            _ = db.Set<PrjTimeEntry>().Add(entry);
            _ = await db.SaveChangesAsync();
            return entry.Id;
        });
    }

    /// <summary>Seeds a cost of the project.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="project">The project.</param>
    /// <param name="date">The day the cost was incurred.</param>
    /// <param name="cost">The cost.</param>
    /// <param name="billable">Whether the cost is billable.</param>
    /// <param name="approval">The approval status.</param>
    /// <param name="source">The cost source type.</param>
    /// <returns>The entry.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A seeding helper with optional columns.")]
    public static Task<Guid> AddCostAsync(this ApiFactory factory, PurchasesWorld world, Guid project, string date, decimal cost, bool billable = true, string approval = PrjCostVocabulary.Approved, string source = PrjCostVocabulary.ExpenseSource)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async db =>
        {
            var company = (await db.Set<PrjProject>().IgnoreQueryFilters().SingleAsync(p => p.Id == project)).CompanyId;
            var entry = new PrjCostEntry
            {
                ProjectId = project,
                CostSourceType = source,
                CostSourceId = Guid.NewGuid(),
                CostCategory = "Travel",
                Description = "Train ticket",
                Quantity = 1m,
                Uom = "EA",
                UnitCost = cost,
                TotalCost = cost,
                IsBillable = billable,
                IncurredDate = DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                ApprovalStatus = approval,
            };
            Track(entry, world.Tenant, company);
            _ = db.Set<PrjCostEntry>().Add(entry);
            _ = await db.SaveChangesAsync();
            return entry.Id;
        });
    }

    /// <summary>Seeds a rate card.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="billRate">The bill rate.</param>
    /// <returns>The rate card.</returns>
    public static Task<Guid> AddRateCardAsync(this ApiFactory factory, PurchasesWorld world, decimal billRate)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async db =>
        {
            var card = new PrjRateCard { BillRate = billRate, CostRate = billRate / 2m, Currency = "EUR" };
            Track(card, world.Tenant, null);
            _ = db.Set<PrjRateCard>().Add(card);
            _ = await db.SaveChangesAsync();
            return card.Id;
        });
    }

    /// <summary>Takes the value away from a billing contract, as a legacy row could have it.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="contract">The contract.</param>
    /// <returns>A task.</returns>
    public static Task ZeroContractValueAsync(this ApiFactory factory, Guid contract)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<PrjBillingContract>().IgnoreQueryFilters().SingleAsync(c => c.Id == contract);
            row.ContractTotalValue = 0m;
            _ = await db.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>Reads the invoice a billing produced from the database.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The project and milestone the invoice is linked to.</returns>
    public static Task<(Guid? Project, Guid? Milestone)> InvoiceLinksAsync(this ApiFactory factory, Guid invoice)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<FatturaFacile.Domain.Sales.Invoice>().IgnoreQueryFilters().SingleAsync(i => i.Id == invoice);
            return (row.ProjectId, row.ProjectMilestoneId);
        });
    }

    private static async Task<Guid> CreateProjectCoreAsync(HttpClient client, PurchasesWorld world, string number, decimal contractValue)
    {
        var project = await client.CreateAsync(Projects, new
        {
            contact_id = world.Supplier,
            project_number = number,
            name = "Project " + number,
            project_type = "consulting",
            billing_method = "time_and_materials",
            contract_value = contractValue,
            planned_start_date = "2026-01-01",
            planned_end_date = "2026-12-31",
            project_manager_user_id = world.Owner,
        });
        return Guid.Parse(project.Id());
    }

    private static async Task<JsonElement> PayloadCoreAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeCoreAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        return body.TryGetProperty("code", out var code) ? code.GetString() : null;
    }

    private static async Task<JsonElement> ActivateContractCoreAsync(HttpClient client, Guid project, object body)
    {
        using var saved = await client.PutContractAsync(project, body);
        Assert.True(saved.IsSuccessStatusCode, saved.StatusCode.ToString());
        using var active = await client.SetStatusAsync(project, "active");
        return await active.PayloadAsync();
    }

    private static void Track<T>(T entity, Guid tenant, Guid? company)
        where T : ITenantEntity, ICompanyEntity
    {
        entity.AssignTenant(tenant);
        entity.AssignCompany(company);
    }
}
