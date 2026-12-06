// <copyright file="AccountsPayableSupplierTermsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PaymentRunsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountsPayableSupplierTermsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_WithAPercentageAndDays_SavesTheAgreement()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermCreate", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_percentage = 2.5, skonto_days = 10, net_days = 30, reference = "C-1", valid_from = "2026-01-01", valid_to = "2026-12-31", notes = "Framework" });
        var term = (await response.ReadJsonAsync()).GetProperty("data");
        var list = await PayablesTestSupport.ReadDataAsync(http, Terms);
        var ofSupplier = await PayablesTestSupport.ReadDataAsync(http, $"{Terms}?supplier_id={world.Supplier}");
        var ofOther = await PayablesTestSupport.ReadDataAsync(http, $"{Terms}?supplier_id={Guid.NewGuid()}");
        var garbage = await PayablesTestSupport.ReadDataAsync(http, Terms + "?supplier_id=abc");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal((world.Supplier.ToString(), "2.50", 10, 30, "C-1", true, "Framework"), (term.GetProperty("supplier_id").GetString(), term.GetProperty("skonto_percentage").GetString(), term.GetProperty("skonto_days").GetInt32(), term.GetProperty("net_days").GetInt32(), term.GetProperty("reference").GetString(), term.GetProperty("is_active").GetBoolean(), term.GetProperty("notes").GetString()));
        Assert.Equal(("2026-01-01", "2026-12-31"), (term.GetProperty("valid_from").GetString(), term.GetProperty("valid_to").GetString()));
        Assert.Equal(term.Id(), Assert.Single(list.EnumerateArray()).Id());
        Assert.Equal(1, ofSupplier.GetArrayLength());
        Assert.Equal(0, ofOther.GetArrayLength());
        Assert.Equal(0, garbage.GetArrayLength());
    }

    [Fact]
    public async Task Create_FromAClause_ReadsTheTerms()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermClause", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, clause = "30 gg data fattura, 2% skonto entro 10 gg" });
        var term = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("2.00", 10, 30), (term.GetProperty("skonto_percentage").GetString(), term.GetProperty("skonto_days").GetInt32(), term.GetProperty("net_days").GetInt32()));
        Assert.Equal("30 gg data fattura, 2% skonto entro 10 gg", term.GetProperty("clause").GetString());
    }

    [Fact]
    public async Task Create_RejectsInvalidBodies()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(Terms, new { });
        var emptyBody = await empty.ReadJsonAsync();
        using var unknownSupplier = await http.PostAsJsonAsync(Terms, new { supplier_id = Guid.NewGuid(), skonto_percentage = 2, skonto_days = 10 });
        var unknownBody = await unknownSupplier.ReadJsonAsync();
        using var daysOnly = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_days = 10 });
        var daysBody = await daysOnly.ReadJsonAsync();
        using var percentageOnly = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_percentage = 2 });
        var percentageBody = await percentageOnly.ReadJsonAsync();
        using var ranges = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_percentage = 0, skonto_days = 366, net_days = 731, reference = new string('r', 101), notes = new string('n', 2001), clause = new string('c', 256), valid_from = "soon", valid_to = "later" });
        var rangesBody = await ranges.ReadJsonAsync();
        using var tooBig = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_percentage = 101, skonto_days = -1, net_days = -1 });
        var tooBigBody = await tooBig.ReadJsonAsync();
        using var reversed = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_percentage = 2, skonto_days = 10, valid_from = "2026-06-01", valid_to = "2026-05-01" });
        var reversedBody = await reversed.ReadJsonAsync();
        using var wrongTypes = await http.PostAsJsonAsync(Terms, new { supplier_id = 4, skonto_percentage = "x", skonto_days = "y", net_days = "z", is_active = "maybe" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("supplier_id"));
        Assert.True(emptyBody.HasError("clause"));
        Assert.True(unknownBody.HasError("supplier_id"));
        Assert.True(daysBody.HasError("skonto_percentage"));
        Assert.True(daysBody.HasError("clause"));
        Assert.True(percentageBody.HasError("skonto_days"));
        foreach (var field in new[] { "skonto_percentage", "skonto_days", "net_days", "reference", "notes", "clause", "valid_from", "valid_to" })
        {
            Assert.True(rangesBody.HasError(field), field);
        }

        foreach (var field in new[] { "skonto_percentage", "skonto_days", "net_days" })
        {
            Assert.True(tooBigBody.HasError(field), field);
        }

        Assert.True(reversedBody.HasError("valid_to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
    }

    [Fact]
    public async Task Create_WithAClauseThatCarriesNoDiscount_IsRejected()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermUnreadable", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, clause = "pay when you can" });
        var list = await PayablesTestSupport.ReadDataAsync(http, Terms);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSent()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermUpdate", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateTermIdAsync(world.Supplier);

        using var notes = await http.PutAsJsonAsync($"{Terms}/{id}", new { notes = "New", is_active = false });
        var changed = (await notes.ReadJsonAsync()).GetProperty("data");
        using var percentage = await http.PutAsJsonAsync($"{Terms}/{id}", new { skonto_percentage = 3 });
        var again = (await percentage.ReadJsonAsync()).GetProperty("data");
        using var clause = await http.PutAsJsonAsync($"{Terms}/{id}", new { clause = "5% entro 8 gg" });
        var fromClause = (await clause.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
        Assert.Equal(("2.00", 10, "New", false), (changed.GetProperty("skonto_percentage").GetString(), changed.GetProperty("skonto_days").GetInt32(), changed.GetProperty("notes").GetString(), changed.GetProperty("is_active").GetBoolean()));
        Assert.Equal(("3.00", 10), (again.GetProperty("skonto_percentage").GetString(), again.GetProperty("skonto_days").GetInt32()));
        Assert.Equal(("5.00", 8, 30), (fromClause.GetProperty("skonto_percentage").GetString(), fromClause.GetProperty("skonto_days").GetInt32(), fromClause.GetProperty("net_days").GetInt32()));
    }

    [Fact]
    public async Task Update_RejectsTheSupplierAndInvalidValuesAndUnknownAgreements()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermUpdateBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateTermIdAsync(world.Supplier);

        using var supplier = await http.PutAsJsonAsync($"{Terms}/{id}", new { supplier_id = world.Supplier });
        var supplierBody = await supplier.ReadJsonAsync();
        using var invalid = await http.PutAsJsonAsync($"{Terms}/{id}", new { skonto_percentage = 0, skonto_days = 400, valid_from = "2026-06-01", valid_to = "2026-01-01" });
        var invalidBody = await invalid.ReadJsonAsync();
        using var unusable = await http.PutAsJsonAsync($"{Terms}/{id}", new { clause = "pay soon" });
        using var missing = await http.PutAsJsonAsync($"{Terms}/{Guid.NewGuid()}", new { notes = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, supplier.StatusCode);
        Assert.True(supplierBody.HasError("supplier_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "skonto_percentage", "skonto_days", "valid_to" })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unusable.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheAgreementOrAnswers404()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermDelete", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateTermIdAsync(world.Supplier);

        using var deleted = await http.DeleteAtAsync($"{Terms}/{id}");
        var body = await deleted.ReadJsonAsync();
        using var again = await http.DeleteAtAsync($"{Terms}/{id}");
        var list = await PayablesTestSupport.ReadDataAsync(http, Terms);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Parse_ReadsAClauseWithoutSavingAnything()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermParse", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Terms + "/parse", new { clause = "2% Skonto innerhalb 10 Tagen, netto 30 Tage" });
        var terms = (await response.ReadJsonAsync()).GetProperty("data");
        using var shorthand = await http.PostAsJsonAsync(Terms + "/parse", new { clause = "2/10 net 30" });
        using var unreadable = await http.PostAsJsonAsync(Terms + "/parse", new { clause = "pay soon" });
        using var missing = await http.PostAsJsonAsync(Terms + "/parse", new { });
        var missingBody = await missing.ReadJsonAsync();
        using var tooLong = await http.PostAsJsonAsync(Terms + "/parse", new { clause = new string('x', 256) });
        var list = await PayablesTestSupport.ReadDataAsync(http, Terms);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("2.00", 10, 30), (terms.GetProperty("skonto_percentage").GetString(), terms.GetProperty("skonto_days").GetInt32(), terms.GetProperty("net_days").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, shorthand.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreadable.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True(missingBody.HasError("clause"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheAgreementOnlyOnce()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermIdem", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "term-" + Guid.NewGuid().ToString("N");
        var body = new { supplier_id = world.Supplier, skonto_percentage = 2, skonto_days = 10 };

        using var first = await http.PostIdempotentAsync(Terms, body, key);
        using var replay = await http.PostIdempotentAsync(Terms, body, key);
        var list = await PayablesTestSupport.ReadDataAsync(http, Terms);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermTenancy", invoices: 0);
        var foreignWorld = await factory.SeedPayablesWorldAsync("ApTermForeign", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(foreignWorld.OwnerEmail);
        var foreignTerm = await foreignClient.CreateTermIdAsync(foreignWorld.Supplier);

        using var update = await http.PutAsJsonAsync($"{Terms}/{foreignTerm}", new { notes = "x" });
        using var delete = await http.DeleteAtAsync($"{Terms}/{foreignTerm}");
        using var foreignSupplier = await http.PostAsJsonAsync(Terms, new { supplier_id = foreignWorld.Supplier, skonto_percentage = 2, skonto_days = 10 });
        var list = await PayablesTestSupport.ReadDataAsync(http, Terms);
        var bySupplier = await PayablesTestSupport.ReadDataAsync(http, $"{Terms}?supplier_id={foreignWorld.Supplier}");

        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignSupplier.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal(0, bySupplier.GetArrayLength());
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheReadWriteLevel()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTermAccess", invoices: 0);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateTermIdAsync(world.Supplier);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var read = await reader.GetAtAsync(Terms);
        using var parse = await reader.PostAsJsonAsync(Terms + "/parse", new { clause = "2/10 net 30" });
        using var create = await reader.PostAsJsonAsync(Terms, new { supplier_id = world.Supplier, skonto_percentage = 2, skonto_days = 10 });
        using var update = await reader.PutAsJsonAsync($"{Terms}/{id}", new { notes = "x" });
        using var delete = await reader.DeleteAtAsync($"{Terms}/{id}");
        var anonymousResponses = new[]
        {
            await anonymous.GetAtAsync(Terms),
            await anonymous.PostAsJsonAsync(Terms, new { }),
            await anonymous.PostAsJsonAsync(Terms + "/parse", new { }),
            await anonymous.PutAsJsonAsync($"{Terms}/{id}", new { }),
            await anonymous.DeleteAtAsync($"{Terms}/{id}"),
        };
        var deniedResponses = new[]
        {
            await denied.GetAtAsync(Terms),
            await denied.PostAsJsonAsync(Terms, new { }),
            await denied.PostAsJsonAsync(Terms + "/parse", new { }),
            await denied.PutAsJsonAsync($"{Terms}/{id}", new { }),
            await denied.DeleteAtAsync($"{Terms}/{id}"),
        };

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.OK, parse.StatusCode);
        foreach (var response in new[] { create, update, delete })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        foreach (var response in anonymousResponses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }

        foreach (var response in deniedResponses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(Terms, new { });
        using var parse = await client.PostAsJsonAsync(Terms + "/parse", new { });
        using var update = await client.PutAsJsonAsync($"{Terms}/{id}", new { });
        using var delete = await client.DeleteAtAsync($"{Terms}/{id}");

        foreach (var response in new[] { create, parse, update, delete })
        {
            Assert.Equal(419, (int)response.StatusCode);
        }
    }
}
