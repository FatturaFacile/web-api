// <copyright file="LedgerTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the general ledger HTTP tests.
/// </summary>
public static class LedgerTestSupport
{
    /// <summary>
    /// The route prefix of the general ledger endpoints.
    /// </summary>
    public const string Root = "/api/v1/general-ledger";

    /// <summary>
    /// The chart of accounts route.
    /// </summary>
    public const string AccountsRoot = Root + "/accounts";

    /// <summary>
    /// The chart of accounts tree route.
    /// </summary>
    public const string TreeRoot = Root + "/accounts-tree";

    /// <summary>
    /// The templates route.
    /// </summary>
    public const string TemplatesRoot = Root + "/account-templates";

    /// <summary>
    /// The account mappings route.
    /// </summary>
    public const string MappingsRoot = Root + "/account-mappings";

    /// <summary>
    /// The accounting templates route.
    /// </summary>
    public const string AccountingTemplatesRoot = Root + "/accounting-templates";

    /// <summary>
    /// The ledger settings route.
    /// </summary>
    public const string SettingsRoot = Root + "/settings";

    /// <summary>
    /// The VAT settings route.
    /// </summary>
    public const string TaxSettingsRoot = Root + "/tax-settings";

    /// <summary>
    /// The subledgers route.
    /// </summary>
    public const string SubledgersRoot = Root + "/subledgers";

    /// <summary>
    /// The cost centers route.
    /// </summary>
    public const string CostCentersRoot = Root + "/cost-centers";

    /// <summary>
    /// The profit centers route.
    /// </summary>
    public const string ProfitCentersRoot = Root + "/profit-centers";

    /// <summary>
    /// The statement schemes route.
    /// </summary>
    public const string StatementSchemesRoot = Root + "/statement-schemes";

    /// <summary>
    /// The payroll settings route.
    /// </summary>
    public const string PayrollSettingsRoot = Root + "/payroll-settings";

    /// <summary>
    /// The fiscal years route.
    /// </summary>
    public const string FiscalYearsRoot = Root + "/fiscal-years";

    /// <summary>
    /// The fiscal periods route.
    /// </summary>
    public const string FiscalPeriodsRoot = Root + "/fiscal-periods";

    /// <summary>
    /// The journals route.
    /// </summary>
    public const string JournalsRoot = Root + "/journals";

    /// <summary>
    /// The recurring journals route.
    /// </summary>
    public const string RecurringJournalsRoot = Root + "/recurring-journals";

    /// <summary>
    /// The scheduled journals route.
    /// </summary>
    public const string ScheduledJournalsRoot = Root + "/scheduled-journals";

    /// <summary>
    /// The journal book (libro giornale) route.
    /// </summary>
    public const string JournalBookRoot = Root + "/journal-book";

    /// <summary>
    /// The accruals and deferrals route.
    /// </summary>
    public const string AccrualsRoot = Root + "/accruals";

    /// <summary>
    /// The FX revaluations route.
    /// </summary>
    public const string FxRevaluationsRoot = Root + "/fx-revaluations";

    /// <summary>
    /// The letterings route.
    /// </summary>
    public const string LetteringsRoot = Root + "/letterings";

    /// <summary>
    /// The reconciliations route.
    /// </summary>
    public const string ReconciliationsRoot = Root + "/reconciliations";

    /// <summary>
    /// The payroll postings route.
    /// </summary>
    public const string PayrollPostingsRoot = Root + "/payroll-postings";

    /// <summary>
    /// The budgets route.
    /// </summary>
    public const string BudgetsRoot = Root + "/budgets";

    /// <summary>
    /// The ledger reports route.
    /// </summary>
    public const string ReportsRoot = Root + "/reports";

    /// <summary>
    /// The audit trail route.
    /// </summary>
    public const string AuditTrailRoot = Root + "/audit-trail";

    /// <summary>
    /// The financial statements route.
    /// </summary>
    public const string FinancialStatementsRoot = Root + "/financial-statements";

    /// <summary>
    /// The FEC export route.
    /// </summary>
    public const string FecRoot = Root + "/fec";

    /// <summary>
    /// The consolidation route.
    /// </summary>
    public const string ConsolidationRoot = Root + "/consolidation";

    /// <summary>
    /// The consolidation groups route.
    /// </summary>
    public const string ConsolidationGroupsRoot = ConsolidationRoot + "/groups";

    /// <summary>
    /// Creates a fiscal year through the API: the calendar year of the number, without periods.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="year">The calendar year.</param>
    /// <returns>The created fiscal year.</returns>
    public static Task<JsonElement> CreateFiscalYearAsync(this HttpClient client, int year)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateFiscalYearCoreAsync(client, year);
    }

    /// <summary>
    /// Returns the calendar year of the number, creating it through the API only when the company has none yet: a ledger that
    /// is open for posting has its years already, and a second year over the same days is refused.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="year">The calendar year.</param>
    /// <returns>The fiscal year.</returns>
    public static Task<JsonElement> EnsureFiscalYearAsync(this HttpClient client, int year)
    {
        ArgumentNullException.ThrowIfNull(client);
        return EnsureFiscalYearCoreAsync(client, year);
    }

    /// <summary>
    /// Returns the period of the number of a fiscal year, creating it through the API only when the year has none yet.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="yearId">The fiscal year.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="number">The period number.</param>
    /// <returns>The fiscal period.</returns>
    public static Task<JsonElement> EnsureFiscalPeriodAsync(this HttpClient client, string yearId, int year, int number)
    {
        ArgumentNullException.ThrowIfNull(client);
        return EnsureFiscalPeriodCoreAsync(client, yearId, year, number);
    }

    /// <summary>
    /// Creates a fiscal period through the API: the month of the number of the year, or the last two days of the year for 13.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="yearId">The fiscal year.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="number">The period number.</param>
    /// <returns>The created fiscal period.</returns>
    public static Task<JsonElement> CreateFiscalPeriodAsync(this HttpClient client, string yearId, int year, int number)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateFiscalPeriodCoreAsync(client, yearId, year, number);
    }

    /// <summary>
    /// Creates a tenant, a foreign tenant, an owner, a read-only accountant and an accountant denied the ledger module.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="label">A label that keeps the data of a test apart.</param>
    /// <returns>The world.</returns>
    public static Task<LedgerWorld> SeedLedgerWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedLedgerWorldCoreAsync(factory, label);
    }

    /// <summary>
    /// Creates an account through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="code">The account code.</param>
    /// <param name="parentId">The parent account, if any.</param>
    /// <param name="type">The account type.</param>
    /// <param name="configure">Extra body fields.</param>
    /// <returns>The created account.</returns>
    public static Task<JsonElement> CreateAccountAsync(this HttpClient client, string code, string? parentId = null, string type = "asset", IDictionary<string, object?>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateAccountCoreAsync(client, code, parentId, type, configure);
    }

    /// <summary>
    /// Creates a cost center through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="code">The cost center code.</param>
    /// <returns>The created cost center.</returns>
    public static Task<JsonElement> CreateCostCenterAsync(this HttpClient client, string code)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateCostCenterCoreAsync(client, code);
    }

    /// <summary>
    /// Builds the body of an account request.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <param name="type">The account type.</param>
    /// <param name="parentId">The parent account, if any.</param>
    /// <returns>The body, which tests may extend.</returns>
    public static IDictionary<string, object?> AccountBody(string code, string type = "asset", string? parentId = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["account_code"] = code,
            ["name"] = "Account " + code,
            ["account_type"] = type,
            ["normal_balance"] = string.Equals(type, "asset", StringComparison.Ordinal) ? "debit" : "credit",
        };
        if (parentId is not null)
        {
            body["parent_account_id"] = parentId;
        }

        return body;
    }

    /// <summary>
    /// Builds the body of a mapping request.
    /// </summary>
    /// <param name="sourceId">The source account.</param>
    /// <param name="targetCode">The target account code.</param>
    /// <returns>The body, which tests may extend.</returns>
    public static IDictionary<string, object?> MappingBody(string sourceId, string targetCode = "22.02") => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["source_account_id"] = sourceId,
        ["source_standard"] = "ch_kmu_pme",
        ["target_standard"] = "it_general_ledger",
        ["target_account_code"] = targetCode,
        ["target_account_name"] = "Target " + targetCode,
    };

    /// <summary>
    /// Builds the body of an accounting template request: the expense is debited, the payable credited with the gross amount and
    /// the VAT account of the chart debited with the tax.
    /// </summary>
    /// <param name="code">The template code.</param>
    /// <returns>The body, which tests may extend.</returns>
    public static IDictionary<string, object?> TemplateBody(string code) => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["code"] = code,
        ["category"] = "expense",
        ["names"] = new { it = "Nome " + code, de = "Name " + code, fr = "Nom " + code, en = "Name " + code },
        ["descriptions"] = new { en = "About " + code },
        ["parameters"] = new object[]
        {
            new { key = "amount", type = "amount" },
            new { key = "tax_rate", type = "rate" },
            new { key = "expense", type = "account" },
            new { key = "payable", type = "account" },
        },
        ["lines"] = new object[]
        {
            new { account = "$expense", side = "debit", amount = "amount", description = "Net" },
            new { account = "2200", side = "debit", amount = "tax" },
            new { account = "$payable", side = "credit", amount = "gross" },
        },
    };

    /// <summary>
    /// Creates an accounting template through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The template body.</param>
    /// <returns>The created template.</returns>
    public static Task<JsonElement> CreateTemplateAsync(this HttpClient client, IDictionary<string, object?> body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateTemplateCoreAsync(client, body);
    }

    /// <summary>
    /// Reads the data of the system template with a code, from the template list.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="code">The template code.</param>
    /// <returns>The system template.</returns>
    public static Task<JsonElement> SystemTemplateAsync(this HttpClient client, string code)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SystemTemplateCoreAsync(client, code);
    }

    /// <summary>
    /// Creates a mapping through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The mapping body.</param>
    /// <returns>The created mapping.</returns>
    public static Task<JsonElement> CreateMappingAsync(this HttpClient client, IDictionary<string, object?> body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateMappingCoreAsync(client, body);
    }

    /// <summary>
    /// Imports a template through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="key">The template key.</param>
    /// <param name="includeDefaultMappings">Whether to create the default mappings.</param>
    /// <returns>The import summary.</returns>
    public static Task<JsonElement> ImportTemplateAsync(this HttpClient client, string key, bool includeDefaultMappings = true)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ImportTemplateCoreAsync(client, key, includeDefaultMappings);
    }

    /// <summary>
    /// Lists the account codes of a response list, in order.
    /// </summary>
    /// <param name="rows">The array of accounts.</param>
    /// <returns>The account codes.</returns>
    public static IReadOnlyList<string> Codes(this JsonElement rows) =>
        [.. rows.EnumerateArray().Select(r => r.GetProperty("account_code").GetString()!)];

    /// <summary>
    /// Makes a user a member of a tenant, so the user may put that tenant in a consolidation group.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="email">The e-mail of the user.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>A task that completes when the membership exists.</returns>
    public static Task GrantMembershipAsync(this ApiFactory factory, string email, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await ctx.Users.FirstAsync(u => u.Email == email);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, TenantRoles.Member);
            return true;
        });
    }

    /// <summary>
    /// Creates a consolidation group through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="name">The name of the group.</param>
    /// <returns>The identifier of the group.</returns>
    public static Task<string> CreateConsolidationGroupAsync(this HttpClient client, string name)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateConsolidationGroupCoreAsync(client, name);
    }

    /// <summary>
    /// Adds a member to a consolidation group through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="groupId">The group.</param>
    /// <param name="tenantId">The tenant of the member.</param>
    /// <returns>The group with its members.</returns>
    public static Task<JsonElement> AddConsolidationMemberAsync(this HttpClient client, string groupId, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return AddConsolidationMemberCoreAsync(client, groupId, tenantId);
    }

    private static async Task<JsonElement> CreateFiscalYearCoreAsync(HttpClient client, int year)
    {
        var text = year.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var body = new { year_code = "FY" + text, start_date = text + "-01-01", end_date = text + "-12-31" };
        using var response = await client.PostAsJsonAsync(new Uri(FiscalYearsRoot, UriKind.Relative), body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> EnsureFiscalYearCoreAsync(HttpClient client, int year)
    {
        var code = "FY" + year.ToString(System.Globalization.CultureInfo.InvariantCulture);
        using var response = await client.GetAsync(new Uri(FiscalYearsRoot + "?per_page=100", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        foreach (var existing in (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray())
        {
            if (string.Equals(existing.GetProperty("year_code").GetString(), code, StringComparison.Ordinal))
            {
                return existing.Clone();
            }
        }

        return await CreateFiscalYearCoreAsync(client, year);
    }

    private static async Task<JsonElement> EnsureFiscalPeriodCoreAsync(HttpClient client, string yearId, int year, int number)
    {
        using var response = await client.GetAsync(new Uri(FiscalYearsRoot + "/" + yearId, UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var shown = (await response.ReadJsonAsync()).GetProperty("data");
        foreach (var existing in shown.GetProperty("periods").EnumerateArray())
        {
            if (existing.GetProperty("period_number").GetInt32() == number)
            {
                return existing.Clone();
            }
        }

        return await CreateFiscalPeriodCoreAsync(client, yearId, year, number);
    }

    private static async Task<JsonElement> CreateFiscalPeriodCoreAsync(HttpClient client, string yearId, int year, int number)
    {
        var start = number == 13 ? new DateOnly(year, 12, 30) : new DateOnly(year, number, 1);
        var end = number == 13 ? new DateOnly(year, 12, 31) : new DateOnly(year, number, DateTime.DaysInMonth(year, number));
        var body = new
        {
            fiscal_year_id = yearId,
            period_number = number,
            period_name = "Period " + number.ToString(System.Globalization.CultureInfo.InvariantCulture),
            start_date = start.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            end_date = end.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
        };
        using var response = await client.PostAsJsonAsync(new Uri(FiscalPeriodsRoot, UriKind.Relative), body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<LedgerWorld> SeedLedgerWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        return new LedgerWorld(world.Tenant, world.Foreign, world.OwnerEmail, world.ReaderEmail, world.LedgerDeniedEmail);
    }

    private static async Task<JsonElement> CreateAccountCoreAsync(HttpClient client, string code, string? parentId, string type, IDictionary<string, object?>? configure)
    {
        var body = AccountBody(code, type, parentId);
        foreach (var (key, value) in configure ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            body[key] = value;
        }

        using var response = await client.PostAsJsonAsync(new Uri(AccountsRoot, UriKind.Relative), body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateCostCenterCoreAsync(HttpClient client, string code)
    {
        using var response = await client.PostAsJsonAsync(new Uri(CostCentersRoot, UriKind.Relative), new { code, name = "Center " + code });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateTemplateCoreAsync(HttpClient client, IDictionary<string, object?> body)
    {
        using var response = await client.PostAsJsonAsync(new Uri(AccountingTemplatesRoot, UriKind.Relative), body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> SystemTemplateCoreAsync(HttpClient client, string code)
    {
        using var response = await client.GetAtAsync(AccountingTemplatesRoot);
        var rows = (await response.ReadJsonAsync()).GetProperty("data");
        return rows.EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), code, StringComparison.Ordinal)).Clone();
    }

    private static async Task<JsonElement> CreateMappingCoreAsync(HttpClient client, IDictionary<string, object?> body)
    {
        using var response = await client.PostAsJsonAsync(new Uri(MappingsRoot, UriKind.Relative), body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> ImportTemplateCoreAsync(HttpClient client, string key, bool includeDefaultMappings)
    {
        using var response = await client.PostAsJsonAsync(new Uri($"{TemplatesRoot}/{key}/import", UriKind.Relative), new { include_default_mappings = includeDefaultMappings });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string> CreateConsolidationGroupCoreAsync(HttpClient client, string name)
    {
        using var response = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name, group_currency = "EUR" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }

    private static async Task<JsonElement> AddConsolidationMemberCoreAsync(HttpClient client, string groupId, Guid tenantId)
    {
        using var response = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{groupId}/members", new { member_tenant_id = tenantId, ownership_percentage = 100, consolidation_method = "full" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
