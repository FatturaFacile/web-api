// <copyright file="AssociationsFundsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the restricted funds (T2-20).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsFundsTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Base = "/api/v1/associations/nonprofit";

    /// <summary>Every route needs a user and the capability; an unknown fund is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedDeskAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var id = Guid.NewGuid();
        foreach (var route in new[] { $"{Base}/funds", $"{Base}/fund-balances", $"{Base}/funds/{id}/movements" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var store = await reader.PostAsJsonAsync($"{Base}/funds", new { });
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        using var update = await reader.PutAsJsonAsync($"{Base}/funds/{id}", new { });
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        using var movement = await reader.PostAsJsonAsync($"{Base}/funds/{id}/movements", new { });
        Assert.Equal(HttpStatusCode.Forbidden, movement.StatusCode);
        using var missing = await owner.GetAsync($"{Base}/funds/{id}/movements");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        using var unknown = await owner.PutAsJsonAsync($"{Base}/funds/{id}", new { name = "x" });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var year = await owner.GetAsync($"{Base}/fund-balances?year=1");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, year.StatusCode);
    }

    /// <summary>A fund is opened, changed and released down to zero but never below.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Fund_NeverGoesBelowZero()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var body = new { code = "ROOF", name = "Roof", fund_type = "temporarily_restricted", description = "Repairs", target_amount = 200m };
        using var created = await owner.PostAsJsonAsync($"{Base}/funds", body);
        var path = $"{Base}/funds/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var duplicate = await owner.PostAsJsonAsync($"{Base}/funds", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var badType = await owner.PostAsJsonAsync($"{Base}/funds", new { code = "X", name = "X", fund_type = "other" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        using var kept = await owner.PutAsJsonAsync(path, new { name = "New roof" });
        Assert.Equal("Repairs", (await kept.DataAsync()).GetProperty("description").GetString());
        using var cleared = await owner.PutAsJsonAsync(path, new { description = (string?)null });
        Assert.Equal(JsonValueKind.Null, (await cleared.DataAsync()).GetProperty("description").ValueKind);
        using var reversed = await owner.PutAsJsonAsync(path, new { starts_on = "2026-02-01", ends_on = "2026-01-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        object Movement(string direction, decimal amount) => new { direction, amount, moved_on = today, description = "Move" };
        using var inflow = await owner.PostAsJsonAsync($"{path}/movements", Movement("inflow", 100m));
        _ = await inflow.DataAsync(HttpStatusCode.Created);
        using var tooMuch = await owner.PostAsJsonAsync($"{path}/movements", Movement("outflow", 101m));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        using var release = await owner.PostAsJsonAsync($"{path}/movements", Movement("outflow", 30m));
        _ = await release.DataAsync(HttpStatusCode.Created);

        using var balances = await owner.GetAsync($"{Base}/fund-balances");
        var data = await balances.DataAsync();
        Assert.Equal("FREE", data.GetProperty("funds")[0].GetProperty("code").GetString());
        Assert.Equal(70m, data.GetProperty("totals").GetProperty("restricted").GetDecimal());
        Assert.Equal(35m, data.GetProperty("funds")[1].GetProperty("progress_percent").GetDecimal());
        using var movements = await owner.GetAsync($"{path}/movements");
        Assert.Equal(2, (await movements.DataAsync()).GetArrayLength());
        using var funds = await owner.GetAsync($"{Base}/funds");
        Assert.Equal(1, (await funds.DataAsync()).GetArrayLength());
    }
}
