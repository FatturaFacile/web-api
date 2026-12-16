// <copyright file="BudgetReportingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Variance, actual volumes, dashboard, files and settings of the budgets over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BudgetReportingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/budgeting";
    private const string Volumes = Root + "/actual-volumes";
    private const string Settings = Root + "/spend-control/settings";

    [Fact]
    public async Task Variance_ComparesWithTheLedgerAndSplitsVolumeAndPrice()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetVariance");
        var version = await scene.VersionAsync("Budget");
        var other = await scene.VersionAsync("Forecast", "forecast");
        _ = await scene.Client.CreateAsync(version + "/lines", new { account_id = scene.Account, period = 1, amount = 1000, quantity = 10 });
        _ = await scene.Client.CreateAsync(other + "/lines", new { account_id = scene.Account, period = 1, amount = 1100 });
        await scene.PostExpenseAsync(new DateOnly(2026, 1, 15), 1300m);
        var volume = await scene.Client.CreateAsync(Volumes, new { account_id = scene.Account, month = "2026-01", quantity = 11 });
        var replaced = await scene.Client.CreateAsync(Volumes, new { account_id = scene.Account, month = "2026-01", quantity = 12 });
        using var invalidVolume = await scene.Client.PostAsJsonAsync(Volumes, new { });
        using var forbidden = await scene.Reader.PostAsJsonAsync(Volumes, new { account_id = scene.Account, month = "2026-01", quantity = 1 });
        using var listed = await scene.Reader.GetAtAsync($"{Volumes}?account_id={scene.Account}&month=2026-01");
        using var badMonth = await scene.Reader.GetAtAsync(Volumes + "?month=2026");

        using var variance = await scene.Reader.GetAtAsync(version + "/variance?through_period=1");
        using var byPeriod = await scene.Reader.GetAtAsync(version + "/variance?group_by=period");
        using var badGroup = await scene.Reader.GetAtAsync(version + "/variance/decomposition?group_by=period");
        using var split = await scene.Reader.GetAtAsync(version + "/variance/decomposition");
        using var compared = await scene.Reader.GetAtAsync($"{version}/compare?with={other[^36..]}");
        using var noOther = await scene.Reader.GetAtAsync(version + "/compare");
        using var unknown = await scene.Reader.GetAtAsync($"{Root}/versions/{Guid.NewGuid()}/variance");
        using var dashboard = await scene.Reader.GetAtAsync(Root + "/dashboard?through_period=1");
        using var notStarted = await scene.Reader.GetAtAsync(Root + "/dashboard?through_period=0");
        using var unknownVersion = await scene.Reader.GetAtAsync($"{Root}/dashboard?version_id={Guid.NewGuid()}");
        using var deleted = await scene.Client.DeleteAtAsync($"{Volumes}/{volume.Id()}");
        using var gone = await scene.Client.DeleteAtAsync($"{Volumes}/{volume.Id()}");

        Assert.Equal(volume.Id(), replaced.Id());
        (await invalidVolume.ReadJsonAsync()).AssertErrors("account_id", "month", "quantity");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("12.000", Text((await Data(listed))[0], "quantity"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        var row = (await Data(variance)).GetProperty("rows")[0];
        Assert.Equal(("300.00", "30.0", "red"), (Text(row, "variance"), Text(row, "variance_percent"), Text(row, "traffic_light")));
        Assert.Equal(HttpStatusCode.OK, byPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badGroup.StatusCode);
        var effects = (await Data(split)).GetProperty("totals");
        Assert.Equal(("200.00", "100.00"), (Text(effects, "volume_variance"), Text(effects, "price_variance")));
        Assert.Equal("100.00", Text((await Data(compared)).GetProperty("totals"), "delta"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noOther.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("1300.00", Text((await Data(dashboard)).GetProperty("totals"), "actual"));
        Assert.Equal("0.00", Text((await Data(notStarted)).GetProperty("totals"), "actual"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownVersion.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Files_AreImportedAndDownloaded()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetFiles");
        var version = await scene.VersionAsync("Budget");

        using var checkedOnly = await ImportAsync(scene.Client, version, "account_code;period;amount\n6500;1;10", ("validate_only", "1"));
        using var failed = await ImportAsync(scene.Client, version, "account_code;period;amount\n9999;1;10");
        using var imported = await ImportAsync(scene.Client, version, "account_code;cost_center_code;period;amount\n6500;CC1;1;10\n6500;CC1;2;20");
        using var replaced = await ImportAsync(scene.Client, version, "account_code;period;amount\n6500;3;5", ("mode", "replace"));
        using var badType = await ImportAsync(scene.Client, version, "x", ("mode", "nope"), name: "budget.xls");
        using var empty = await ImportAsync(scene.Client, version, "\n");
        using var broken = await ImportAsync(scene.Client, version, "not a zip", name: "budget.xlsx");
        using var modeOnly = new StringContent("merge");
        using var withoutFile = new MultipartFormDataContent { { modeOnly, "mode" } };
        using var noFile = await scene.Client.PostAsync(new Uri(version + "/import", UriKind.Relative), withoutFile);
        using var forbidden = await ImportAsync(scene.Reader, version, "account_code;period;amount\n6500;1;10");
        using var lines = await scene.Reader.GetAtAsync(version + "/lines");
        using var history = await scene.Reader.GetAtAsync(version + "/imports");
        using var template = await scene.Reader.GetAtAsync(version + "/import-template");
        using var pack = await scene.Reader.GetAtAsync(version + "/executive-pack?through_period=3");
        using var badPeriod = await scene.Reader.GetAtAsync(version + "/executive-pack?through_period=13");

        Assert.Equal("validated", Text(await Data(checkedOnly), "status"));
        Assert.Equal(("failed", 1), (Text(await Data(failed), "status"), (await Data(failed)).GetProperty("error_rows").GetInt32()));
        Assert.Equal(2, (await Data(imported)).GetProperty("imported_rows").GetInt32());
        Assert.Equal("imported", Text(await Data(replaced), "status"));
        (await badType.ReadJsonAsync()).AssertErrors("file", "mode");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
        (await noFile.ReadJsonAsync()).AssertErrors("file");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(["5.00"], (await Data(lines)).EnumerateArray().Select(l => Text(l, "amount")));
        Assert.Equal(4, (await Data(history)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, template.StatusCode);
        Assert.Equal("budget-pack-2026.xlsx", pack.Content.Headers.ContentDisposition?.FileNameStar);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
    }

    [Fact]
    public async Task Settings_HaveDefaultsAndAreChangedByTheControllers()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetSettings");

        using var defaults = await scene.Reader.GetAtAsync(Settings);
        using var saved = await scene.Client.PutAsJsonAsync(Settings, new { amber_threshold_percent = 3 });
        using var again = await scene.Client.PutAsJsonAsync(Settings, new { override_validity_days = 7 });
        using var crossed = await scene.Client.PutAsJsonAsync(Settings, new { amber_threshold_percent = 50 });
        using var invalid = await scene.Client.PutAsJsonAsync(Settings, new { red_threshold_percent = -1 });
        using var forbidden = await scene.Reader.PutAsJsonAsync(Settings, new { override_validity_days = 7 });

        Assert.Equal("5.00", Text(await Data(defaults), "amber_threshold_percent"));
        Assert.Equal("3.00", Text(await Data(saved), "amber_threshold_percent"));
        Assert.Equal(("3.00", 7), (Text(await Data(again), "amber_threshold_percent"), (await Data(again)).GetProperty("override_validity_days").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    private static async Task<JsonElement> Data(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<HttpResponseMessage> ImportAsync(HttpClient client, string version, string content, (string Name, string Value)? field = null, string name = "budget.csv")
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        form.Add(file, "file", name);
        if (field is { } extra)
        {
            form.Add(new StringContent(extra.Value), extra.Name);
        }

        return await client.PostAsync(new Uri(version + "/import", UriKind.Relative), form);
    }

    private sealed class Scene : IAsyncDisposable
    {
        private readonly ApiFactory _factory;
        private readonly Guid _tenant;

        private Scene(ApiFactory factory, Guid tenant, HttpClient client, HttpClient reader, Guid account)
        {
            _factory = factory;
            _tenant = tenant;
            Client = client;
            Reader = reader;
            Account = account;
        }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public Guid Account { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            var account = await factory.InGlobalScopeAsync(async context =>
            {
                var expense = new LedgerAccount("6500", "Office supplies", LedgerAccountTypes.Expense, NormalBalances.Debit);
                expense.AssignTenant(world.Tenant);
                var costCenter = new CostCenter("CC1", "Sales");
                costCenter.AssignTenant(world.Tenant);
                context.AddRange(expense, costCenter);
                _ = await context.SaveChangesAsync();
                return expense.Id;
            });
            return new Scene(factory, world.Tenant, await factory.CreateBearerClientAsync(world.OwnerEmail), await factory.CreateBearerClientAsync(world.ReaderEmail), account);
        }

        public async Task<string> VersionAsync(string name, string type = "budget") =>
            $"{Root}/versions/{(await Client.CreateAsync(Root + "/versions", new { name, fiscal_year = 2026, version_type = type, currency = "EUR", granularity = "monthly" })).Id()}";

        public async Task PostExpenseAsync(DateOnly date, decimal amount)
        {
            var year = await Client.CreateFiscalYearAsync(date.Year);
            var period = await Client.CreateFiscalPeriodAsync(year.Id(), date.Year, date.Month);
            var periodId = Guid.Parse(period.Id(), CultureInfo.InvariantCulture);
            _ = await _factory.InGlobalScopeAsync(async context =>
            {
                var journal = new JournalEntry(periodId, "BUD-1", date, date, "Expense", "statutory", "general");
                journal.AssignTenant(_tenant);
                journal.Post(DateTime.UtcNow, null);
                var line = new JournalLine(journal.Id, date, 1, Account, "Expense", amount, 0m, "EUR", 1m, null, null);
                line.AssignTenant(_tenant);
                context.AddRange(journal, line);
                return await context.SaveChangesAsync();
            });
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
