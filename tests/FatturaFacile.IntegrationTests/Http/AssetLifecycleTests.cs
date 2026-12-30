// <copyright file="AssetLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The capitalization, the lifecycle events, the books and the depreciation views of an asset.</summary>
/// <param name="factory">The API host.</param>
public sealed class AssetLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/eam";

    private const string Assets = Root + "/assets";

    [Fact]
    public async Task Acquire_CapitalizesTheAsset_AndOpensItsBooks()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeAcquire", 1);

        var (status, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        using var books = await scene.Client.GetAtAsync($"{Assets}/{asset}/books");

        Assert.Equal(HttpStatusCode.Created, status);
        Assert.Equal(HttpStatusCode.OK, books.StatusCode);
        var ledgers = (await books.ReadJsonAsync()).Strings("ledger_type");
        Assert.Contains("statutory", ledgers);
        Assert.Contains("tax", ledgers);
    }

    [Fact]
    public async Task Capitalize_BooksTheAssetOnce_AndRefusesWrongInput()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeCapitalize", 2);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: false);
        var (_, ghostSource) = await scene.AcquireAsync(scene.Lines[1], capitalize: false);

        using var wrong = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/capitalize", new { capitalized_cost = -1, depreciation_method = "magic", pro_rata_convention = "weekly" });
        using var salvage = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/capitalize", new { capitalized_cost = 500m, salvage_value = 800m });
        using var done = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/capitalize", new { capitalized_cost = 1000m, salvage_value = 100m, capitalization_date = "2026-03-01", in_service_date = "2026-03-15", depreciation_method = "straight_line", pro_rata_convention = "monthly", useful_life_years = 4 });
        using var again = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/capitalize", new { capitalization_date = "2026-03-01" });
        using var unposted = await scene.Client.PostAsJsonAsync($"{Assets}/{ghostSource}/capitalize", new { capitalization_date = "2026-04-01", auto_post_to_gl = false });
        using var missing = await scene.Client.PostAsJsonAsync($"{Assets}/{Guid.NewGuid()}/capitalize", new { });
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{asset}/capitalize", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("capitalized_cost", "depreciation_method", "pro_rata_convention");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, salvage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        var body = (await done.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("capitalized", "1000.00", "100.00", 4), (Text(body, "status"), Text(body, "capitalized_cost"), Text(body, "salvage_value"), body.GetProperty("useful_life_years").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unposted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Capitalize_RefusesAPostingOutsideTheFiscalYears()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeNoPeriod", 1);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: false);

        using var refused = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/capitalize", new { capitalization_date = "1999-01-01" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
    }

    [Fact]
    public async Task Commission_PutsACapitalizedAssetInService()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeCommission", 2);
        var (_, ready) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        var (_, fresh) = await scene.AcquireAsync(scene.Lines[1], capitalize: false);

        using var commissioned = await scene.Client.PostAsJsonAsync($"{Assets}/{ready}/commission", new { commissioning_date = "2026-04-01" });
        using var notReady = await scene.Client.PostAsJsonAsync($"{Assets}/{fresh}/commission", new { });
        using var missing = await scene.Client.PostAsJsonAsync($"{Assets}/{Guid.NewGuid()}/commission", new { });
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{ready}/commission", new { });

        Assert.Equal(HttpStatusCode.OK, commissioned.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(Text((await commissioned.ReadJsonAsync()).GetProperty("data"), "status")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notReady.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Transfer_MovesTheAsset_AndIsListedInTheHistory()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeTransfer", 1);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        var location = await scene.Client.CreateAsync(Root + "/locations", new { code = "DEST", name = "Destination" });

        using var empty = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/transfer", new { });
        using var unknown = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/transfer", new { to_location_id = Guid.NewGuid() });
        var project = await scene.Client.CreateProjectAsync(scene.World, "EAM-LIFE-P1");
        using var unknownProject = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/transfer", new { to_location_id = location.Id(), to_project_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownProject.StatusCode);
        (await unknownProject.ReadJsonAsync()).AssertErrors("to_project_id");
        using var moved = await scene.Client.PostIdempotentAsync($"{Assets}/{asset}/transfer", new { to_location_id = location.Id(), to_project_id = project, transfer_date = "2026-05-02", reason = "Reorganization" }, "eam-transfer-1");
        using var history = await scene.Client.GetAtAsync($"{Assets}/{asset}/history");
        using var missing = await scene.Client.PostAsJsonAsync($"{Assets}/{Guid.NewGuid()}/transfer", new { to_location_id = location.Id() });
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{asset}/transfer", new { to_location_id = location.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("to_location_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("to_location_id");
        Assert.Equal(HttpStatusCode.Created, moved.StatusCode);
        var transfer = (await moved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((location.Id(), "Reorganization"), (Text(transfer, "to_location_id"), Text(transfer, "reason")));
        var transfers = (await history.ReadJsonAsync()).GetProperty("data").GetProperty("transfers");
        Assert.Equal(1, transfers.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Improve_AddsToTheCostOfTheAsset()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeImprove", 2);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        var (_, fresh) = await scene.AcquireAsync(scene.Lines[1], capitalize: false);

        using var improved = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/improve", new { amount = 250m, description = "New spindle", improvement_date = "2026-06-01", extends_useful_life_months = 12, affects_tax_book = true, purchase_invoice_number = "INV-77" });
        using var unposted = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/improve", new { amount = 10m, description = "Paint", auto_post_to_gl = false });
        using var wrong = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/improve", new { amount = 0m, supplier_id = Guid.NewGuid() });
        using var notCapitalized = await scene.Client.PostAsJsonAsync($"{Assets}/{fresh}/improve", new { amount = 10m, description = "Early" });
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{asset}/improve", new { amount = 10m, description = "Nope" });

        Assert.Equal(HttpStatusCode.Created, improved.StatusCode);
        var improvement = (await improved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("250.00", "New spindle", 12), (Text(improvement, "amount"), Text(improvement, "description"), improvement.GetProperty("extends_useful_life_months").GetInt32()));
        Assert.Equal(HttpStatusCode.Created, unposted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("amount", "description");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notCapitalized.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Valuate_ImpairsThenReversesTheImpairment()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeImpair", 2);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        var (_, fresh) = await scene.AcquireAsync(scene.Lines[1], capitalize: false);

        using var empty = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { });
        using var noLoss = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { valuation_type = "impairment", fair_value = 2000m });
        using var notCapitalized = await scene.Client.PostAsJsonAsync($"{Assets}/{fresh}/valuate", new { valuation_type = "impairment", fair_value = 10m });
        using var noImpairment = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/reverse-impairment", new { recoverable_amount = 900m });
        using var impaired = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { valuation_type = "impairment", fair_value = 600m, value_in_use = 500m, valuation_date = "2026-06-30", appraiser_name = "Expert", reason = "Obsolete", apply_to_tax_book = true });
        using var notAbove = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/reverse-impairment", new { recoverable_amount = 500m });
        using var reversed = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/reverse-impairment", new { recoverable_amount = 800m, reason = "Recovered" });
        using var wrong = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/reverse-impairment", new { recoverable_amount = -1 });
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { valuation_type = "impairment", fair_value = 1m });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("valuation_type", "fair_value");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLoss.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notCapitalized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noImpairment.StatusCode);
        Assert.Equal(HttpStatusCode.Created, impaired.StatusCode);
        var valuation = (await impaired.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("impairment", "1000.00", "600.00", "400.00", "Expert"), (Text(valuation, "valuation_type"), Text(valuation, "carrying_amount_before"), Text(valuation, "carrying_amount_after"), Text(valuation, "impairment_loss_amount"), Text(valuation, "appraiser_name")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAbove.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("recoverable_amount");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Valuate_RevaluesTheAsset_ToItsFairValue()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeRevalue", 1);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);

        using var same = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { valuation_type = "revaluation", fair_value = 1000m });
        using var up = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { valuation_type = "revaluation", fair_value = 1200m, valuation_date = "2026-07-01", auto_post_to_gl = false });
        using var down = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/valuate", new { valuation_type = "revaluation", fair_value = 1100m, valuation_date = "2026-08-01" });
        using var history = await scene.Client.GetAtAsync($"{Assets}/{asset}/history");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, same.StatusCode);
        Assert.Equal(HttpStatusCode.Created, up.StatusCode);
        var raised = (await up.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("200.00", "1200.00"), (Text(raised, "adjustment_amount"), Text(raised, "carrying_amount_after")));
        Assert.Equal(HttpStatusCode.Created, down.StatusCode);
        Assert.Equal("-100.00", Text((await down.ReadJsonAsync()).GetProperty("data"), "adjustment_amount"));
        Assert.Equal(2, (await history.ReadJsonAsync()).GetProperty("data").GetProperty("valuations").GetArrayLength());
    }

    [Fact]
    public async Task Dispose_PreviewsThenRetiresTheAsset()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeDispose", 3);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        var (_, partial) = await scene.AcquireAsync(scene.Lines[1], capitalize: true);
        var (_, fresh) = await scene.AcquireAsync(scene.Lines[2], capitalize: false);

        using var empty = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/dispose/preview", new { });
        using var preview = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/dispose/preview", new { disposal_type = "sale", proceeds_amount = 700m, disposal_costs = 20m, disposal_date = "2026-09-30" });
        using var noInvoice = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/dispose", new { disposal_type = "sale", proceeds_amount = 700m, sales_invoice_id = Guid.NewGuid(), disposal_date = "2026-09-30" });
        using var wrong = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/dispose", new { disposal_type = "gift", disposed_percentage = 0, proceeds_amount = -1 });
        using var half = await scene.Client.PostAsJsonAsync($"{Assets}/{partial}/dispose", new { disposal_type = "sale", disposed_percentage = 50m, proceeds_amount = 300m, disposal_date = "2026-09-30", fiscal_gain_spread_years = 3, disposal_document_number = "DOC-1", reason = "Half sold" });
        using var scrapped = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/dispose", new { disposal_type = "scrap", disposal_date = "2026-10-01", auto_post_to_gl = true });
        using var closed = await scene.Client.PostAsJsonAsync($"{Assets}/{asset}/dispose", new { disposal_type = "scrap", disposal_date = "2026-10-01" });
        using var notCapitalized = await scene.Client.PostAsJsonAsync($"{Assets}/{fresh}/dispose", new { disposal_type = "scrap" });
        using var history = await scene.Client.GetAtAsync($"{Assets}/{asset}/history");
        using var forbiddenPreview = await scene.Reader.PostAsJsonAsync($"{Assets}/{asset}/dispose/preview", new { disposal_type = "scrap" });
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{asset}/dispose", new { disposal_type = "scrap" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("disposal_type");
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var figures = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("sale", "700.00", "680.00"), (Text(figures, "disposal_type"), Text(figures, "proceeds_amount"), Text(figures, "net_proceeds")));
        Assert.True(figures.GetProperty("proposed_gl_lines").GetArrayLength() > 0);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("disposal_type", "disposed_percentage", "proceeds_amount");
        Assert.Equal(HttpStatusCode.Created, half.StatusCode);
        Assert.True((await half.ReadJsonAsync()).GetProperty("data").GetProperty("is_partial").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, scrapped.StatusCode);
        Assert.False((await scrapped.ReadJsonAsync()).GetProperty("data").GetProperty("is_partial").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        // An asset that was never capitalized can still be scrapped
        Assert.Equal(HttpStatusCode.Created, notCapitalized.StatusCode);
        Assert.Equal(1, (await history.ReadJsonAsync()).GetProperty("data").GetProperty("disposals").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Books_AreReadAndConfigured()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeBooks", 1);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);

        using var tax = await scene.Client.PutAsJsonAsync($"{Assets}/{asset}/books/tax", new { depreciation_method = "declining_balance", rate_percent = 25m, useful_life_months = 48, declining_balance_factor = 1.5m, pro_rata_convention = "daily", switch_to_straight_line = false, immediate_expensing = false, first_year_half_rate = true, pro_memoria_value = 1m, fiscal_regime = "it_dm_1988" });
        using var alias = await scene.Client.PutAsJsonAsync($"{Assets}/{asset}/books/civil", new { rate_percent = 10m });
        using var wrong = await scene.Client.PutAsJsonAsync($"{Assets}/{asset}/books/tax", new { fiscal_regime = "moon", depreciation_method = "magic", rate_percent = 0, pro_rata_convention = "weekly" });
        using var unsupported = await scene.Client.PutAsJsonAsync($"{Assets}/{asset}/books/shadow", new { rate_percent = 10m });
        using var missing = await scene.Client.PutAsJsonAsync($"{Assets}/{Guid.NewGuid()}/books/tax", new { rate_percent = 10m });
        using var forbidden = await scene.Reader.PutAsJsonAsync($"{Assets}/{asset}/books/tax", new { rate_percent = 10m });
        using var read = await scene.Client.GetAtAsync($"{Assets}/{asset}/books");
        using var readMissing = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/books");
        using var readerRead = await scene.Reader.GetAtAsync($"{Assets}/{asset}/books");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var unauthenticated = await anonymous.GetAtAsync($"{Assets}/{asset}/books");

        Assert.Equal(HttpStatusCode.OK, tax.StatusCode);
        var book = (await tax.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("tax", "declining_balance", 48, "daily"), (Text(book, "ledger_type"), Text(book, "depreciation_method"), book.GetProperty("useful_life_months").GetInt32(), Text(book, "pro_rata_convention")));
        Assert.Equal(HttpStatusCode.OK, alias.StatusCode);
        Assert.Equal("statutory", Text((await alias.ReadJsonAsync()).GetProperty("data"), "ledger_type"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("fiscal_regime", "depreciation_method", "rate_percent", "pro_rata_convention");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(2, (await read.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, readMissing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Schedules_AreProjectedInParallel_AndPreviewed()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamLifeSchedules", 2);
        var (_, asset) = await scene.AcquireAsync(scene.Lines[0], capitalize: true);
        var (_, fresh) = await scene.AcquireAsync(scene.Lines[1], capitalize: false);

        using var parallel = await scene.Client.GetAtAsync($"{Assets}/{asset}/parallel-schedules?period_type=yearly&periods=3");
        using var defaults = await scene.Client.GetAtAsync($"{Assets}/{asset}/parallel-schedules");
        using var badParallel = await scene.Client.GetAtAsync($"{Assets}/{asset}/parallel-schedules?period_type=weekly&periods=0");
        using var preview = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-preview?period_type=monthly&periods=12&ledger_type=statutory");
        using var taxPreview = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-preview?ledger_type=fiscal&units_per_period=10.5");
        using var badPreview = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-preview?ledger_type=x&period_type=weekly&periods=abc&units_per_period=-1");
        using var tooMany = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-preview?periods=601&units_per_period=1.234");
        using var freshPreview = await scene.Client.GetAtAsync($"{Assets}/{fresh}/depreciation-preview");
        using var schedules = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-schedules");
        using var taxSchedules = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-schedules?ledger_type=tax");
        using var badSchedules = await scene.Client.GetAtAsync($"{Assets}/{asset}/depreciation-schedules?ledger_type=nope");
        using var missing = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/depreciation-preview");
        using var missingParallel = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/parallel-schedules");
        using var missingSchedules = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/depreciation-schedules");
        using var missingHistory = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/history");

        Assert.Equal(HttpStatusCode.OK, parallel.StatusCode);
        var plan = (await parallel.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("yearly", "statutory", "tax"), (Text(plan, "period_type"), Text(plan.GetProperty("books").GetProperty("statutory"), "ledger_type"), Text(plan.GetProperty("books").GetProperty("tax"), "ledger_type")));
        Assert.True(plan.GetProperty("rows").GetArrayLength() > 0);
        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        Assert.Equal(HttpStatusCode.OK, badParallel.StatusCode);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var rows = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.True(rows.GetArrayLength() > 0);
        Assert.Equal(("2026-03", "1000.00"), (Text(rows[0], "period_code"), Text(rows[0], "opening_book_value")));
        Assert.Equal(HttpStatusCode.OK, taxPreview.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPreview.StatusCode);
        (await badPreview.ReadJsonAsync()).AssertErrors("ledger_type", "period_type", "periods", "units_per_period");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        (await tooMany.ReadJsonAsync()).AssertErrors("periods", "units_per_period");
        Assert.Equal(HttpStatusCode.OK, freshPreview.StatusCode);
        Assert.Equal(HttpStatusCode.OK, schedules.StatusCode);
        Assert.Equal(0, (await schedules.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, taxSchedules.StatusCode);
        Assert.Equal(HttpStatusCode.OK, badSchedules.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingParallel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingSchedules.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingHistory.StatusCode);
    }

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    /// <summary>A tenant with an open ledger, a category and the invoice lines the assets are registered from.</summary>
    private sealed class Scene : IAsyncDisposable
    {
        private Scene(PurchasesWorld world, HttpClient client, HttpClient reader, string category, IReadOnlyList<Guid> lines)
        {
            World = world;
            Client = client;
            Reader = reader;
            Category = category;
            Lines = lines;
        }

        public PurchasesWorld World { get; }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public string Category { get; }

        public IReadOnlyList<Guid> Lines { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label, int lines)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2024, DateTime.UtcNow.Year + 2);
            var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-" + label, Net = 1000m * lines, Lines = lines });
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
            var category = await client.CreateAsync(Root + "/categories", new { code = "LIFE", name = "Lifecycle", useful_life_years = 5, statutory_rate_percent = 20m, salvage_value_percent = 10m });
            return new Scene(world, client, reader, category.Id(), invoice.LineIds);
        }

        public async Task<(HttpStatusCode Status, string Asset)> AcquireAsync(Guid line, bool capitalize)
        {
            using var response = await Client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = line, category_id = Category, capitalize, capitalization_date = "2026-03-01", in_service_date = "2026-03-01" });
            var body = await response.ReadJsonAsync();
            return (response.StatusCode, response.StatusCode == HttpStatusCode.Created ? body.GetProperty("data").Id() : string.Empty);
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
