// <copyright file="ProcurementGrIrClosingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementGrIrTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementGrIrClosingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Preview_ReturnsTheGoodsReceivedNotInvoicedWithoutWritingAnything()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrPreview");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var preview = await http.ReadDataAsync($"{Root}/preview?period={CurrentPeriod}");
        var list = await http.ReadDataAsync(Root);

        Assert.Equal(CurrentPeriod, preview.GetProperty("period_key").GetString());
        Assert.Equal("40.00", preview.GetProperty("total_amount").GetString());
        Assert.Equal(1, preview.GetProperty("line_count").GetInt32());
        Assert.Equal(JsonValueKind.Null, preview.GetProperty("existing_run").ValueKind);
        var line = Assert.Single(preview.GetProperty("lines").EnumerateArray());
        Assert.Equal(("4.0000", "0.0000", "40.00"), (line.GetProperty("open_quantity").GetString(), line.GetProperty("invoiced_quantity").GetString(), line.GetProperty("amount_base").GetString()));
        Assert.Contains(preview.GetProperty("accounts").GetProperty("accounting_standard").GetString(), new[] { "oic", "swiss_or" });
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Preview_NetsTheReturnsAndShowsTheExistingClosing()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReturns");
        var (order, supplier, line) = await SeedReceivedAsync(world.Tenant, 6m);
        await factory.AddGrIrReturnAsync(world.Tenant, order, supplier, line, Today, 2m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.RunClosingAsync(CurrentPeriod);

        var preview = await http.ReadDataAsync($"{Root}/preview?period={CurrentPeriod}");

        Assert.Equal("40.00", preview.GetProperty("total_amount").GetString());
        Assert.Equal("posted", preview.GetProperty("existing_run").GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("?period=2026-13")]
    [InlineData("?period=2026-1")]
    [InlineData("?period=abc")]
    public async Task Preview_WithAMissingOrInvalidPeriod_Returns422(string query)
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrPreviewBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{Root}/preview{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("period"));
    }

    [Fact]
    public async Task Run_ClosesThePeriodAndAccruesTheOpenGoods()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrRun");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var run = await http.RunClosingAsync(CurrentPeriod);

        Assert.Equal(("posted", "pending", "40.00", 1), (run.GetProperty("status").GetString(), run.GetProperty("reversal_status").GetString(), run.GetProperty("total_amount").GetString(), run.GetProperty("line_count").GetInt32()));
        Assert.NotEqual(JsonValueKind.Null, run.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(1, run.GetProperty("lines").GetArrayLength());
        Assert.Equal(1, await factory.GrIrRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Run_AgainForTheSamePeriod_ReturnsTheExistingClosingWith200()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrRunTwice");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await http.RunClosingAsync(CurrentPeriod);
        var second = await http.RunClosingAsync(CurrentPeriod, HttpStatusCode.OK);

        Assert.Equal(first.GetProperty("id").GetString(), second.GetProperty("id").GetString());
        Assert.Equal(1, await factory.GrIrRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Run_OfAPastPeriod_ReversesTheAccrualAtOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrRunPast");
        var (order, _, line) = await SeedReceivedAsync(world.Tenant, 0m);
        var previous = Today.AddMonths(-1);
        await factory.AddGrIrReceiptAsync(world.Tenant, order, line, new DateOnly(previous.Year, previous.Month, 1), 3m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var run = await http.RunClosingAsync(PreviousPeriod);

        Assert.Equal(("reversed", "posted"), (run.GetProperty("status").GetString(), run.GetProperty("reversal_status").GetString()));
        Assert.NotEqual(JsonValueKind.Null, run.GetProperty("reversed_at").ValueKind);
    }

    [Fact]
    public async Task Run_WhenNothingWasReceived_StoresAClosingWithoutAccrual()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrNothing");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var run = await http.RunClosingAsync("2020-01");

        Assert.Equal(("no_accrual", "not_required", "0.00", 0), (run.GetProperty("status").GetString(), run.GetProperty("reversal_status").GetString(), run.GetProperty("total_amount").GetString(), run.GetProperty("line_count").GetInt32()));
        Assert.Equal("2020-02-01", run.GetProperty("reversal_date").GetString());
    }

    [Fact]
    public async Task Run_RejectsAMissingInvalidOrMistypedPeriod()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrRunBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await http.PostAsJsonAsync(new Uri(Root, UriKind.Relative), new { });
        using var invalid = await http.PostAsJsonAsync(new Uri(Root, UriKind.Relative), new { period = "2026/05" });
        using var mistyped = await http.PostAsJsonAsync(new Uri(Root, UriKind.Relative), new { period = 5 });

        Assert.All(new[] { missing, invalid, mistyped }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.True((await missing.ReadJsonAsync()).HasError("period"));
        Assert.True((await mistyped.ReadJsonAsync()).HasError("period"));
        Assert.Equal(0, await factory.GrIrRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Run_WithAnIdempotencyKey_ClosesThePeriodOnlyOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "grir-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(Root, new { period = "2020-03" }, key);
        using var replay = await http.PostIdempotentAsync(Root, new { period = "2020-03" }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, await factory.GrIrRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Show_ReturnsTheClosingWithItsLines()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrShow");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.RunClosingAsync(CurrentPeriod);

        var shown = await http.ReadDataAsync($"{Root}/{run.GetProperty("id").GetString()}");

        Assert.Equal(CurrentPeriod, shown.GetProperty("period_key").GetString());
        var line = Assert.Single(shown.GetProperty("lines").EnumerateArray());
        Assert.Equal(("4.0000", "10.000000", "40.00"), (line.GetProperty("received_quantity").GetString(), line.GetProperty("unit_price").GetString(), line.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task Show_OfAnUnknownClosing_Returns404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrShow404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_ReturnsTheClosingsNewestPeriodFirstAndPaginates()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var period in new[] { "2020-01", "2020-03", "2020-02" })
        {
            _ = await http.RunClosingAsync(period);
        }

        var all = await http.ReadDataAsync(Root);
        var paged = await http.ReadDataAsync($"{Root}?per_page=1&page=2");

        Assert.Equal(["2020-03", "2020-02", "2020-01"], all.EnumerateArray().Select(r => r.GetProperty("period_key").GetString()));
        Assert.Equal("2020-02", Assert.Single(paged.EnumerateArray()).GetProperty("period_key").GetString());
        Assert.All(all.EnumerateArray(), r => Assert.False(r.TryGetProperty("lines", out var lines) && lines.ValueKind == JsonValueKind.Array));
    }

    [Fact]
    public async Task Reverse_PostsTheReversalWithTheGivenReasonAndDate()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReverse");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.RunClosingAsync(CurrentPeriod);
        var date = Today.AddMonths(2).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        var reversed = await http.PostForDataAsync($"{Root}/{run.GetProperty("id").GetString()}/reverse", new { reason = "Invoice arrived", reversal_date = date }, HttpStatusCode.OK);

        Assert.Equal(("reversed", "posted", "Invoice arrived", date), (reversed.GetProperty("status").GetString(), reversed.GetProperty("reversal_status").GetString(), reversed.GetProperty("reversal_reason").GetString(), reversed.GetProperty("reversal_date").GetString()));
    }

    [Fact]
    public async Task Reverse_WithoutABody_UsesThePlannedDate()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReverseNoBody");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.RunClosingAsync(CurrentPeriod);

        using var response = await http.PostNoBodyAsync($"{Root}/{run.GetProperty("id").GetString()}/reverse");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(run.GetProperty("reversal_date").GetString(), data.GetProperty("reversal_date").GetString());
        Assert.Equal("reversed", data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Reverse_TwiceOrWithoutAccrualOrBeforeThePeriodEnd_Returns422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReverseBad");
        _ = await SeedReceivedAsync(world.Tenant, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accrued = (await http.RunClosingAsync(CurrentPeriod)).GetProperty("id").GetString();
        var empty = (await http.RunClosingAsync("2020-04")).GetProperty("id").GetString();
        var early = Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        using var beforeEnd = await http.PostAsJsonAsync(new Uri($"{Root}/{accrued}/reverse", UriKind.Relative), new { reversal_date = early });
        using var noAccrual = await http.PostAsJsonAsync(new Uri($"{Root}/{empty}/reverse", UriKind.Relative), new { });
        _ = await http.PostForDataAsync($"{Root}/{accrued}/reverse", new { }, HttpStatusCode.OK);
        using var again = await http.PostAsJsonAsync(new Uri($"{Root}/{accrued}/reverse", UriKind.Relative), new { });

        Assert.All(new[] { beforeEnd, noAccrual, again }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.True((await beforeEnd.ReadJsonAsync()).HasError("reversal_date"));
        Assert.True((await noAccrual.ReadJsonAsync()).HasError("status"));
        Assert.True((await again.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task Reverse_RejectsATooLongReasonAndAMistypedDate()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReverseTypes");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await http.RunClosingAsync("2020-05")).GetProperty("id").GetString();

        using var tooLong = await http.PostAsJsonAsync(new Uri($"{Root}/{id}/reverse", UriKind.Relative), new { reason = new string('x', 501) });
        using var mistyped = await http.PostAsJsonAsync(new Uri($"{Root}/{id}/reverse", UriKind.Relative), new { reversal_date = "tomorrow" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mistyped.StatusCode);
        Assert.True((await mistyped.ReadJsonAsync()).HasError("reversal_date"));
    }

    [Fact]
    public async Task Reverse_OfAnUnknownClosing_Returns404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReverse404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(new Uri($"{Root}/{Guid.NewGuid()}/reverse", UriKind.Relative), new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var statuses = await SendAllAsync(anonymous, Guid.NewGuid());

        Assert.Equal(5, statuses.Length);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrDenied");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var statuses = await SendAllAsync(denied, Guid.NewGuid());

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal(0, await factory.GrIrRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotRunOrReverse()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrReader");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Root);
        using var preview = await reader.GetAtAsync($"{Root}/preview?period={CurrentPeriod}");
        using var run = await reader.PostAsJsonAsync(new Uri(Root, UriKind.Relative), new { period = "2020-06" });
        using var reverse = await reader.PostAsJsonAsync(new Uri($"{Root}/{Guid.NewGuid()}/reverse", UriKind.Relative), new { });

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (list.StatusCode, preview.StatusCode, run.StatusCode, reverse.StatusCode));
        Assert.Equal(0, await factory.GrIrRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var run = await client.PostAsJsonAsync(new Uri(Root, UriKind.Relative), new { period = "2020-07" });
        using var reverse = await client.PostAsJsonAsync(new Uri($"{Root}/{Guid.NewGuid()}/reverse", UriKind.Relative), new { });

        Assert.Equal((419, 419), ((int)run.StatusCode, (int)reverse.StatusCode));
    }

    [Fact]
    public async Task ClosingsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("GrIrTenancy");
        var foreignWorld = await factory.SeedProcurementPostingWorldAsync("GrIrForeign");
        using var foreign = await factory.CreateBearerClientAsync(foreignWorld.OwnerEmail);
        var foreignRun = (await foreign.RunClosingAsync("2020-08")).GetProperty("id").GetString();
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var list = await http.ReadDataAsync(Root);
        using var show = await http.GetAtAsync($"{Root}/{foreignRun}");
        using var reverse = await http.PostAsJsonAsync(new Uri($"{Root}/{foreignRun}/reverse", UriKind.Relative), new { });
        var sameMonth = await http.RunClosingAsync("2020-08");

        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (show.StatusCode, reverse.StatusCode));
        Assert.NotEqual(foreignRun, sameMonth.GetProperty("id").GetString());
    }

    private static async Task<HttpStatusCode[]> SendAllAsync(HttpClient client, Guid id)
    {
        var responses = new[]
        {
            await client.GetAtAsync(Root),
            await client.GetAtAsync($"{Root}/preview?period={CurrentPeriod}"),
            await client.GetAtAsync($"{Root}/{id}"),
            await client.PostAsJsonAsync(new Uri(Root, UriKind.Relative), new { period = "2020-09" }),
            await client.PostAsJsonAsync(new Uri($"{Root}/{id}/reverse", UriKind.Relative), new { }),
        };
        try
        {
            return [.. responses.Select(r => r.StatusCode)];
        }
        finally
        {
            foreach (var response in responses)
            {
                response.Dispose();
            }
        }
    }

    private async Task<(Guid Order, Guid Supplier, Guid Line)> SeedReceivedAsync(Guid tenant, decimal accepted)
    {
        var supplier = await factory.AddSupplierAsync(tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
        var line = Assert.Single(await factory.LineIdsAsync(order));
        if (accepted > 0m)
        {
            await factory.AddGrIrReceiptAsync(tenant, order, line, Today, accepted);
        }

        return (order, supplier, line);
    }
}
