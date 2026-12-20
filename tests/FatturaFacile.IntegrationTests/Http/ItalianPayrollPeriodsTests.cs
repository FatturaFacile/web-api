// <copyright file="ItalianPayrollPeriodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The periods and the accounting import of the Italian payroll over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ItalianPayrollPeriodsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ItalianPayrollTestSupport.Root;

    /// <summary>A month is opened once, listed and read, and another company does not see it.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Periods_AreOpened_Listed_AndRead()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayPeriods");
        var other = await factory.SeedPurchasesWorldAsync("ItPayPeriodsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var legalEntity = Guid.NewGuid();

        using var empty = await owner.GetAsync($"{Root}/periods");
        using var created = await owner.PostAsJsonAsync($"{Root}/periods", new { year = 2026, month = 3, include_tredicesima = true });
        using var again = await owner.PostAsJsonAsync($"{Root}/periods", new { year = "2026", month = 3 });
        using var entity = await owner.PostAsJsonAsync($"{Root}/periods", new { year = 2026, month = 3, legal_entity_id = legalEntity, include_quattordicesima = true });
        using var april = await owner.PostAsJsonAsync($"{Root}/periods", new { year = 2026, month = 4 });
        var period = (await created.ReadJsonAsync()).GetProperty("data");
        var id = period.GetProperty("id").GetString();
        var repeated = (await again.ReadJsonAsync()).GetProperty("data");
        var withEntity = (await entity.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(2026, period.GetProperty("year").GetInt32());
        Assert.Equal(3, period.GetProperty("month").GetInt32());
        Assert.True(period.GetProperty("include_tredicesima").GetBoolean());
        Assert.False(period.GetProperty("include_quattordicesima").GetBoolean());
        Assert.Equal("attendance_open", period.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, period.GetProperty("validated_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, period.GetProperty("validation_report").ValueKind);
        Assert.False(period.GetProperty("accounting_imported").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(id, repeated.GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.Created, entity.StatusCode);
        Assert.NotEqual(id, withEntity.GetProperty("id").GetString());
        Assert.Equal(legalEntity.ToString(), withEntity.GetProperty("legal_entity_id").GetString());
        Assert.Equal(HttpStatusCode.Created, april.StatusCode);

        var seeded = await factory.SeedPeriodAsync(world.Tenant, 2025, 12);
        using var listed = await owner.GetAsync($"{Root}/periods?per_page=50");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var filtered = await owner.GetAsync($"{Root}/periods?filter_like[status]=attendance");
        using var shown = await owner.GetAsync($"{Root}/periods/{id}");
        using var shownSeeded = await owner.GetAsync($"{Root}/periods/{seeded}");
        using var foreignShow = await otherOwner.GetAsync($"{Root}/periods/{id}");
        using var foreignList = await otherOwner.GetAsync($"{Root}/periods");

        Assert.Equal(4, rows.Length);
        Assert.Equal([4, 3, 3, 12], [.. rows.Select(r => r.GetProperty("month").GetInt32())]);
        Assert.Equal(4, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
        Assert.Equal(0, (await shownSeeded.ReadJsonAsync()).GetProperty("data").GetProperty("validation_report").GetProperty("errors").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The period routes reject bad bodies and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Periods_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayPeriodErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.NewGuid();

        using var empty = await owner.PostAsJsonAsync($"{Root}/periods", new { });
        using var range = await owner.PostAsJsonAsync($"{Root}/periods", new { year = 1999, month = 13 });
        using var high = await owner.PostAsJsonAsync($"{Root}/periods", new { year = 2101, month = 0 });
        using var typed = await owner.PostAsJsonAsync($"{Root}/periods", new { year = "x", month = "y", legal_entity_id = "z", include_tredicesima = "maybe" });
        using var missing = await owner.GetAsync($"{Root}/periods/{unknown}");
        using var forbiddenList = await member.GetAsync($"{Root}/periods");
        using var forbiddenStore = await member.PostAsJsonAsync($"{Root}/periods", new { year = 2026, month = 3 });
        using var forbiddenShow = await member.GetAsync($"{Root}/periods/{unknown}");
        using var unauthorized = await anonymous.GetAsync($"{Root}/periods");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("year"));
        Assert.True((await empty.ReadJsonAsync()).HasError("month"));
        Assert.True((await range.ReadJsonAsync()).HasError("year"));
        Assert.True((await range.ReadJsonAsync()).HasError("month"));
        Assert.True((await high.ReadJsonAsync()).HasError("year"));
        Assert.True((await high.ReadJsonAsync()).HasError("month"));
        var typedErrors = await typed.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "year", "month", "legal_entity_id", "include_tredicesima" })
        {
            Assert.True(typedErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The figures are posted to the ledger, the employee nets are recorded and the import happens once.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task AccountingImport_PostsTheEntry_AndRecordsTheNets()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayAccounting");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(owner);
        await ConfigureAccountsAsync(owner, accounts);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Rossi");
        var other = await factory.SeedEmployeeAsync(world.Tenant, "Luca", "Bianchi");
        _ = await factory.SeedDistributionAsync(world.Tenant, period, other, cedolino: null, cu: null, net: 100m);

        using var imported = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(new[] { new { employee_id = employee, net_amount = 1100.5m }, new { employee_id = other, net_amount = 1099.5m } }));
        using var again = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(null));
        using var shown = await owner.GetAsync($"{Root}/periods/{period}");
        using var listed = await owner.GetAsync($"{Root}/periods");
        var data = (await imported.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.ImportAsync(period);
        var distributions = await factory.DistributionsAsync(period);

        Assert.Equal(HttpStatusCode.Created, imported.StatusCode);
        Assert.Equal("2200.00", data.GetProperty("net_payable").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("gl_journal_entry_id").ValueKind);
        Assert.NotNull(stored);
        Assert.Equal(900m, stored.InpsEmployerContribution);
        Assert.Equal(20m, stored.InailAccrual);
        Assert.Equal(data.GetProperty("gl_journal_entry_id").GetString(), stored.GlJournalEntryId.ToString());
        Assert.Equal(2, distributions.Count);
        Assert.Equal(1100.5m, distributions.Single(d => d.EmployeeId == employee).NetAmount);
        Assert.Equal(1099.5m, distributions.Single(d => d.EmployeeId == other).NetAmount);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.True((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("accounting_imported").GetBoolean());
        Assert.True((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single().GetProperty("accounting_imported").GetBoolean());
    }

    /// <summary>All-zero figures are recorded without an entry, and the figures without INAIL default it to zero.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task AccountingImport_WithZeroFigures_PostsNothing()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayAccountingZero");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);

        using var imported = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", new
        {
            total_gross_wages = 0,
            inps_employee_withholding = 0,
            inps_employer_contribution = 0,
            irpef_withholding = 0,
            regional_municipal_addizionali = 0,
            tfr_monthly_accrual = 0,
            tfr_fondo_tesoreria_or_previdenza = 0,
            net_payable = 0,
            company_id = Guid.NewGuid(),
            employee_nets = Array.Empty<object>(),
        });
        var data = (await imported.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.ImportAsync(period);

        Assert.Equal(HttpStatusCode.Created, imported.StatusCode);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("gl_journal_entry_id").ValueKind);
        Assert.Equal("0.00", data.GetProperty("net_payable").GetString());
        Assert.NotNull(stored);
        Assert.Equal(0m, stored.InailAccrual);
    }

    /// <summary>The import refuses missing ledger accounts, unbalanced figures and unknown employees.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task AccountingImport_RefusesWhatCannotBePosted()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayAccountingRefused");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(owner);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);

        using var unconfigured = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(null));
        await ConfigureAccountsAsync(owner, accounts);
        using var unbalanced = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(null, net: 2000m));
        using var stranger = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(new[] { new { employee_id = Guid.NewGuid(), net_amount = 1m } }));
        var closed = await factory.SeedPeriodAsync(world.Tenant, 2030, 1);
        using var noFiscalPeriod = await owner.PostAsJsonAsync($"{Root}/periods/{closed}/accounting-import", Figures(null));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfigured.StatusCode);
        Assert.True((await unconfigured.ReadJsonAsync()).HasError("gl_accounts"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unbalanced.StatusCode);
        Assert.True((await unbalanced.ReadJsonAsync()).HasError("net_payable"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.True((await stranger.ReadJsonAsync()).HasError("employee_nets.0.employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFiscalPeriod.StatusCode);
        Assert.Null(await factory.ImportAsync(period));
    }

    /// <summary>The import rejects bad bodies, unknown periods and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task AccountingImport_RejectsBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayAccountingErrors");
        var other = await factory.SeedPurchasesWorldAsync("ItPayAccountingErrorsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);

        using var empty = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", new { });
        using var bad = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", new { total_gross_wages = -1, net_payable = 1.234, inail_accrual = -2, employee_nets = new object[] { new { } } });
        using var typed = await owner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", new { total_gross_wages = "abc", company_id = "nope", employee_nets = new[] { new { employee_id = "x", net_amount = "y" } } });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/periods/{Guid.NewGuid()}/accounting-import", Figures(null));
        using var foreign = await otherOwner.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(null));
        using var forbidden = await member.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(null));
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/periods/{period}/accounting-import", Figures(null));
        var emptyErrors = await empty.ReadJsonAsync();
        var badErrors = await bad.ReadJsonAsync();
        var typedErrors = await typed.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "total_gross_wages", "inps_employee_withholding", "inps_employer_contribution", "irpef_withholding", "regional_municipal_addizionali", "tfr_monthly_accrual", "tfr_fondo_tesoreria_or_previdenza", "net_payable" })
        {
            Assert.True(emptyErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var field in new[] { "total_gross_wages", "net_payable", "inail_accrual", "employee_nets.0.employee_id", "employee_nets.0.net_amount" })
        {
            Assert.True(badErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "total_gross_wages", "company_id", "employee_nets.0.employee_id", "employee_nets.0.net_amount" })
        {
            Assert.True(typedErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static object Figures(object? nets, decimal net = 2200m) => new
    {
        total_gross_wages = 3000m,
        inps_employee_withholding = 300m,
        inps_employer_contribution = 900m,
        irpef_withholding = 400m,
        regional_municipal_addizionali = 100m,
        tfr_monthly_accrual = 200m,
        tfr_fondo_tesoreria_or_previdenza = 50m,
        inail_accrual = 20m,
        net_payable = net,
        employee_nets = nets,
    };

    private static async Task ConfigureAccountsAsync(HttpClient owner, LedgerJournalsTests.JournalAccounts accounts)
    {
        var debit = new[] { "gross_wages", "employer_inps", "tfr_accrual" };
        var credit = new[] { "net_payable", "inps_payable", "irpef_payable", "addizionali_payable", "tfr_fund" };
        using var response = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new
        {
            accounts = debit.Select(role => new { role, account_id = accounts.Debit }).Concat(credit.Select(role => new { role, account_id = accounts.Credit })).ToArray(),
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
