// <copyright file="PaymentTermsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PaymentTermsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/payment-terms";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract_AndInstallmentsAreReplaced()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Path, new
        {
            code = " NET30 ",
            name = " Net 30 ",
            days = 30,
            end_of_month = true,
            discount_percent = 2,
            discount_days = 10,
            sdi_terms_code = "TP01",
            installments = new[] { new { percent = 40, days = 30 }, new { percent = 60, days = 60 } },
        });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var kept = await client.PatchAsJsonAsync($"{Path}/{id}", new { name = "Net 30 days" });
        using var replaced = await client.PutAsJsonAsync($"{Path}/{id}", new { installments = new[] { new { percent = 100, days = 15 } } });
        using var cleared = await client.PatchAsJsonAsync($"{Path}/{id}", new { installments = Array.Empty<object>() });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var gone = await client.GetAtAsync($"{Path}/{id}");
        var installments = data.GetProperty("installments").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("NET30", data.GetProperty("code").GetString());
        Assert.Equal("Net 30", data.GetProperty("name").GetString());
        Assert.Equal(30, data.GetProperty("days").GetInt32());
        Assert.True(data.GetProperty("end_of_month").GetBoolean());
        Assert.Equal("2.00", data.GetProperty("discount_percent").GetString());
        Assert.Equal(10, data.GetProperty("discount_days").GetInt32());
        Assert.Equal("TP01", data.GetProperty("sdi_terms_code").GetString());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal([1, 2], installments.Select(i => i.GetProperty("sequence").GetInt32()));
        Assert.Equal(["40.00", "60.00"], installments.Select(i => i.GetProperty("percent").GetString()));
        Assert.Equal([30, 60], installments.Select(i => i.GetProperty("days").GetInt32()));
        Assert.Equal(2, (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("installments").GetArrayLength());
        var keptData = (await kept.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Net 30 days", keptData.GetProperty("name").GetString());
        Assert.Equal(2, keptData.GetProperty("installments").GetArrayLength());
        var replacedInstallments = (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("installments");
        Assert.Equal(1, replacedInstallments.GetArrayLength());
        Assert.Equal(15, replacedInstallments[0].GetProperty("days").GetInt32());
        Assert.Equal(0, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("installments").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutOptionalFields_UsesTheDefaults()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var term = await client.CreateAsync(Path, new { code = "DEF", name = "Defaults" });

        Assert.Equal(PaymentTerm.DefaultDays, term.GetProperty("days").GetInt32());
        Assert.False(term.GetProperty("end_of_month").GetBoolean());
        Assert.Equal(JsonValueKind.Null, term.GetProperty("discount_percent").ValueKind);
        Assert.Equal(JsonValueKind.Null, term.GetProperty("discount_days").ValueKind);
        Assert.Equal(JsonValueKind.Null, term.GetProperty("sdi_terms_code").ValueKind);
        Assert.Equal(0, term.GetProperty("installments").GetArrayLength());
    }

    [Fact]
    public async Task Discount_NeedsBothHalves_AndIsClearedAsAPair()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreateAsync(Path, new { code = "DSC", name = "Discount", discount_percent = 3, discount_days = 7 });

        using var daysOnly = await client.PatchAsJsonAsync($"{Path}/{term.Id()}", new { discount_days = 12 });
        using var both = await client.PatchAsJsonAsync($"{Path}/{term.Id()}", new { discount_percent = 4, discount_days = 12 });
        using var cleared = await client.PatchAsJsonAsync($"{Path}/{term.Id()}", new { discount_percent = (decimal?)null });
        var bothData = (await both.ReadJsonAsync()).GetProperty("data");
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, daysOnly.StatusCode);
        Assert.True((await daysOnly.ReadJsonAsync()).HasError("discount_percent"));
        Assert.Equal("4.00", bothData.GetProperty("discount_percent").GetString());
        Assert.Equal(12, bothData.GetProperty("discount_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("discount_percent").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("discount_days").ValueKind);
    }

    [Fact]
    public async Task Index_ListsSharedAndTenantTermsOrderedByNameWithTheirInstallments()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        var prefix = "Q" + Guid.NewGuid().ToString("N")[..6];
        await factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.PaymentTerms.Add(new PaymentTerm("SH" + prefix[1..], prefix + " shared C"));
            var foreign = new PaymentTerm("FR" + prefix[1..], prefix + " foreign F");
            foreign.AssignTenant(world.Foreign);
            ctx.PaymentTerms.Add(foreign);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Path, new { code = "B" + prefix[1..], name = prefix + " own B", installments = new[] { new { percent = 100, days = 5 } } });
        _ = await client.CreateAsync(Path, new { code = "A" + prefix[1..], name = prefix + " own A" });

        using var list = await client.GetAtAsync(Path);
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray()
            .Where(t => t.GetProperty("name").GetString()!.StartsWith(prefix, StringComparison.Ordinal))
            .ToArray();

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal([prefix + " own A", prefix + " own B", prefix + " shared C"], rows.Select(t => t.GetProperty("name").GetString()));
        Assert.Equal([0, 1, 0], rows.Select(t => t.GetProperty("installments").GetArrayLength()));
    }

    [Fact]
    public async Task SharedTerms_AreReadableAndSchedulableButReadOnlyForTenantUsers()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        var code = "S" + Guid.NewGuid().ToString("N")[..8];
        var sharedId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var shared = new PaymentTerm(code, "Shared term");
            ctx.PaymentTerms.Add(shared);
            await ctx.SaveChangesAsync();
            return shared.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await client.GetAtAsync($"{Path}/{sharedId}");
        using var schedule = await client.GetAtAsync($"{Path}/{sharedId}/schedule?amount=100&date=2026-01-01");
        using var update = await client.PatchAsJsonAsync($"{Path}/{sharedId}", new { name = "Changed" });
        using var delete = await client.DeleteAtAsync($"{Path}/{sharedId}");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await show.ReadJsonAsync()).GetProperty("data").GetProperty("tenant_id").ValueKind);
        Assert.Equal(HttpStatusCode.OK, schedule.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal("global_record_read_only", (await update.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Path, new { code = "TAKEN", name = "Taken" });

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var duplicate = await client.PostAsJsonAsync(Path, new { code = "TAKEN", name = "Again" });
        using var tooLong = await client.PostAsJsonAsync(Path, new { code = new string('c', PaymentTerm.CodeMaxLength + 1), name = new string('n', PaymentTerm.NameMaxLength + 1) });
        using var badDays = await client.PostAsJsonAsync(Path, new { code = "D1", name = "D1", days = PaymentTerm.MaxDays + 1, sdi_terms_code = "TP99" });
        using var daysText = await client.PostAsJsonAsync(Path, new { code = "D2", name = "D2", days = "abc", discount_percent = "x", end_of_month = "maybe" });
        using var fractionalDays = await client.PostAsJsonAsync(Path, new { code = "D3", name = "D3", days = 30.5 });
        using var halfDiscount = await client.PostAsJsonAsync(Path, new { code = "D4", name = "D4", discount_days = 5 });
        using var otherHalf = await client.PostAsJsonAsync(Path, new { code = "D5", name = "D5", discount_percent = 5 });
        using var discountRange = await client.PostAsJsonAsync(Path, new { code = "D6", name = "D6", discount_percent = 150, discount_days = -1 });

        Assert.True((await missing.ReadJsonAsync()).HasError("code"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        var tooLongBody = await tooLong.ReadJsonAsync();
        Assert.True(tooLongBody.HasError("code"));
        Assert.True(tooLongBody.HasError("name"));
        var badDaysBody = await badDays.ReadJsonAsync();
        Assert.True(badDaysBody.HasError("days"));
        Assert.True(badDaysBody.HasError("sdi_terms_code"));
        var textBody = await daysText.ReadJsonAsync();
        Assert.True(textBody.HasError("days"));
        Assert.True(textBody.HasError("discount_percent"));
        Assert.True(textBody.HasError("end_of_month"));
        Assert.True((await fractionalDays.ReadJsonAsync()).HasError("days"));
        Assert.True((await halfDiscount.ReadJsonAsync()).HasError("discount_percent"));
        Assert.True((await otherHalf.ReadJsonAsync()).HasError("discount_days"));
        var rangeBody = await discountRange.ReadJsonAsync();
        Assert.True(rangeBody.HasError("discount_percent"));
        Assert.True(rangeBody.HasError("discount_days"));
        foreach (var response in new[] { missing, duplicate, tooLong, badDays, daysText, fractionalDays, halfDiscount, otherHalf, discountRange })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task TypeErrorsAndRuleErrors_AreMergedWithNestedInstallmentKeys()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string body = /*lang=json,strict*/ """
            { "code": 5, "name": "", "installments": [ { "percent": "abc", "days": 10 }, { "percent": 0, "days": 999 }, { "days": "x" }, 7 ] }
            """;

        using var response = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent(body, Encoding.UTF8, "application/json"));
        using var notAnArray = await client.PostAsJsonAsync(Path, new { code = "NA", name = "NA", installments = "x" });
        using var objectInstead = await client.PostAsJsonAsync(Path, new { code = "NO", name = "NO", installments = new { percent = 100 } });
        var json = await response.ReadJsonAsync();
        var errors = json.GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("The code field must be a string.", errors.GetProperty("code")[0].GetString());
        Assert.True(errors.TryGetProperty("name", out _));
        Assert.Equal("The installments.0.percent field must be a number.", errors.GetProperty("installments.0.percent")[0].GetString());
        Assert.False(errors.TryGetProperty("installments.0.days", out _));
        Assert.True(errors.TryGetProperty("installments.1.percent", out _));
        Assert.True(errors.TryGetProperty("installments.1.days", out _));
        Assert.True(errors.TryGetProperty("installments.2.percent", out _));
        Assert.Equal("The installments.2.days field must be an integer.", errors.GetProperty("installments.2.days")[0].GetString());
        Assert.True(errors.TryGetProperty("installments.3.percent", out _));
        Assert.True(errors.TryGetProperty("installments.3.days", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnArray.StatusCode);
        Assert.Equal("The installments field must be an array.", (await notAnArray.ReadJsonAsync()).GetProperty("errors").GetProperty("installments")[0].GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, objectInstead.StatusCode);
    }

    [Fact]
    public async Task Schedule_SplitsTheAmountIntoDueDatesWithTheEarlyPaymentDiscount()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreateAsync(Path, new
        {
            code = "SCH",
            name = "Schedule",
            discount_percent = 2,
            discount_days = 10,
            installments = new[] { new { percent = 40, days = 30 }, new { percent = 60, days = 60 } },
        });

        using var response = await client.GetAtAsync($"{Path}/{term.Id()}/schedule?amount=1000&date=2026-01-15");
        var body = await response.ReadJsonAsync();
        var data = body.GetProperty("data");
        var entries = data.GetProperty("installments").EnumerateArray().ToArray();
        var discount = data.GetProperty("discount");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(term.Id(), data.GetProperty("payment_term_id").GetString());
        Assert.Equal("SCH", data.GetProperty("code").GetString());
        Assert.Equal("2026-01-15", data.GetProperty("base_date").GetString());
        Assert.Equal(1000m, data.GetProperty("total").AsDecimal());
        Assert.Equal(["2026-02-14", "2026-03-16"], entries.Select(e => e.GetProperty("due_date").GetString()));
        Assert.Equal([400m, 600m], entries.Select(e => e.GetProperty("amount").AsDecimal()));
        Assert.Equal([40m, 60m], entries.Select(e => e.GetProperty("percent").AsDecimal()));
        Assert.Equal([1, 2], entries.Select(e => e.GetProperty("sequence").GetInt32()));
        Assert.Equal(2m, discount.GetProperty("percent").AsDecimal());
        Assert.Equal(10, discount.GetProperty("days").GetInt32());
        Assert.Equal("2026-01-25", discount.GetProperty("deadline").GetString());
        Assert.Equal(20m, discount.GetProperty("amount").AsDecimal());
    }

    [Fact]
    public async Task Schedule_LastInstallmentAbsorbsTheRoundingDifference()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreateAsync(Path, new
        {
            code = "RND",
            name = "Rounding",
            installments = new[] { new { percent = 33.33, days = 0 }, new { percent = 33.33, days = 30 }, new { percent = 33.34, days = 60 } },
        });

        using var response = await client.GetAtAsync($"{Path}/{term.Id()}/schedule?amount=100.10&date=2026-01-31");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var amounts = data.GetProperty("installments").EnumerateArray().Select(e => e.GetProperty("amount").AsDecimal()).ToArray();

        Assert.Equal([33.36m, 33.36m, 33.38m], amounts);
        Assert.Equal(100.10m, amounts.Sum());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("discount").ValueKind);
    }

    [Fact]
    public async Task Schedule_HonorsEndOfMonthAndFallsBackToASingleInstallment()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var endOfMonth = await client.CreateAsync(Path, new { code = "EOM", name = "End of month", days = 30, end_of_month = true });
        var plain = await client.CreateAsync(Path, new { code = "PLN", name = "Plain", days = 45 });

        using var eom = await client.GetAtAsync($"{Path}/{endOfMonth.Id()}/schedule?amount=250&date=2026-01-15");
        using var single = await client.GetAtAsync($"{Path}/{plain.Id()}/schedule?amount=250.555&date=2026-01-15");
        var eomEntry = (await eom.ReadJsonAsync()).GetProperty("data").GetProperty("installments")[0];
        var singleEntries = (await single.ReadJsonAsync()).GetProperty("data").GetProperty("installments");

        Assert.Equal("2026-02-28", eomEntry.GetProperty("due_date").GetString());
        Assert.Equal(250m, eomEntry.GetProperty("amount").AsDecimal());
        Assert.Equal(1, singleEntries.GetArrayLength());
        Assert.Equal("2026-03-01", singleEntries[0].GetProperty("due_date").GetString());
        Assert.Equal(100m, singleEntries[0].GetProperty("percent").AsDecimal());
        Assert.Equal(250.56m, singleEntries[0].GetProperty("amount").AsDecimal());
    }

    [Fact]
    public async Task Schedule_WithoutADate_CountsFromToday()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreateAsync(Path, new { code = "TDY", name = "Today", days = 0 });
        var before = DateOnly.FromDateTime(DateTime.UtcNow);

        using var response = await client.GetAtAsync($"{Path}/{term.Id()}/schedule?amount=10");
        var baseDate = DateOnly.Parse((await response.ReadJsonAsync()).GetProperty("data").GetProperty("base_date").GetString()!, CultureInfo.InvariantCulture);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.InRange(baseDate, before, before.AddDays(1));
    }

    [Fact]
    public async Task Schedule_RejectsBadQueriesAndUnknownTerms()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = new PaymentTerm("FRN" + Guid.NewGuid().ToString("N")[..8], "Foreign term");
            foreign.AssignTenant(world.Foreign);
            ctx.PaymentTerms.Add(foreign);
            await ctx.SaveChangesAsync();
            return foreign.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreateAsync(Path, new { code = "BAD", name = "Bad queries" });
        var schedule = $"{Path}/{term.Id()}/schedule";

        using var missingAmount = await client.GetAtAsync(schedule);
        using var zeroAmount = await client.GetAtAsync($"{schedule}?amount=0");
        using var negativeAmount = await client.GetAtAsync($"{schedule}?amount=-5");
        using var textAmount = await client.GetAtAsync($"{schedule}?amount=abc&date=yesterday");
        using var unknown = await client.GetAtAsync($"{Path}/{Guid.CreateVersion7()}/schedule?amount=10");
        using var foreign = await client.GetAtAsync($"{Path}/{foreignId}/schedule?amount=10");

        Assert.True((await missingAmount.ReadJsonAsync()).HasError("amount"));
        Assert.True((await zeroAmount.ReadJsonAsync()).HasError("amount"));
        Assert.True((await negativeAmount.ReadJsonAsync()).HasError("amount"));
        var textBody = await textAmount.ReadJsonAsync();
        Assert.True(textBody.HasError("amount"));
        Assert.True(textBody.HasError("date"));
        foreach (var response in new[] { missingAmount, zeroAmount, negativeAmount, textAmount })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheInstallmentsAndUnknownTermsAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreateAsync(Path, new { code = "DEL", name = "Delete me", installments = new[] { new { percent = 50, days = 1 }, new { percent = 50, days = 2 } } });
        var id = Guid.Parse(term.Id());

        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var again = await client.DeleteAtAsync($"{Path}/{id}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{Guid.CreateVersion7()}", new { name = "x" });
        var remaining = await factory.InGlobalScopeAsync(ctx => ctx.PaymentTermInstallments.CountAsync(i => i.PaymentTermId == id));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(0, remaining);
    }

    [Fact]
    public async Task OtherTenantsTerms_AreInvisible()
    {
        var world = await factory.SeedCatalogWorldAsync("Terms");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = new PaymentTerm("FRX" + Guid.NewGuid().ToString("N")[..8], "Foreign secret");
            foreign.AssignTenant(world.Foreign);
            ctx.PaymentTerms.Add(foreign);
            await ctx.SaveChangesAsync();
            return foreign.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Path);
        using var show = await client.GetAtAsync($"{Path}/{foreignId}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{foreignId}", new { name = "Hijacked" });
        using var delete = await client.DeleteAtAsync($"{Path}/{foreignId}");

        Assert.DoesNotContain("Foreign secret", (await list.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
