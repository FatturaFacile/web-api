// <copyright file="CustomsSettingsAndMasterDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Customs;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The settings and the code tables of customs, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsSettingsAndMasterDataTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = CustomsTestSupport.Root + "/settings";
    private const string Tariffs = CustomsTestSupport.Root + "/master-data/tariff-numbers";

    /// <summary>The settings start with the local channel and keep what was saved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_StartWithTheLocalChannelAndKeepWhatWasSaved()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var initial = await client.GetAtAsync(Settings);
        using var saved = await client.PutJsonAsync(Settings, new { channel = "edec", trader_identification_number = "CHE123456789", declarant_number = 12, customs_account = "1234" });
        using var partial = await client.PutJsonAsync(Settings, new { auto_retrieve = true });

        Assert.Equal("local", (await initial.DataAsync()).GetProperty("channel").GetString());
        var first = await saved.DataAsync();
        Assert.Equal("edec", first.GetProperty("channel").GetString());
        var second = await partial.DataAsync();
        Assert.Equal("edec", second.GetProperty("channel").GetString());
        Assert.True(second.GetProperty("auto_retrieve").GetBoolean());
        Assert.Equal(CustomsTestSupport.Id(first), CustomsTestSupport.Id(second));
    }

    /// <summary>Wrong settings are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreValidated()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsSettingsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PutJsonAsync(Settings, new { channel = "fax", customs_account = "12a", declarant_country = "switzerland", receipt_role = 7 });
        using var unknownAccount = await client.PutJsonAsync(Settings, new { duty_expense_account_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownAccount.StatusCode);
    }

    /// <summary>A company adds, changes, searches and deletes its codes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MasterData_IsMaintainedByTheCompany()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsCodes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Tariffs, new { code = "73181500", name_en = "Screws", valid_from = "2026-01-01" });
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
        using var duplicate = await client.PostJsonAsync(Tariffs, new { code = "73181500" });
        using var updated = await client.PutJsonAsync($"{Tariffs}/{id}", new { name_de = "Schrauben" });
        using var found = await client.GetAtAsync(Tariffs + "?search=schraub&valid_on=2026-06-01");
        using var expired = await client.GetAtAsync(Tariffs + "?valid_on=2025-06-01");
        using var otherTable = await client.PutJsonAsync($"{CustomsTestSupport.Root}/master-data/countries/{id}", new { name_de = "X" });
        using var deleted = await client.DeleteAtAsync($"{Tariffs}/{id}");
        using var gone = await client.DeleteAtAsync($"{Tariffs}/{id}");
        using var unknownTable = await client.GetAtAsync(CustomsTestSupport.Root + "/master-data/colours");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("Schrauben", (await updated.DataAsync()).GetProperty("name_de").GetString());
        Assert.Equal(1, (await found.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await expired.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, otherTable.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTable.StatusCode);
    }

    /// <summary>A generic code is listed for every company and cannot be changed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MasterData_GenericRowsAreReadOnly()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsGenericCodes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new CustomsMasterRecord { DataType = CustomsMasterDataTypes.DocumentTypes, Code = "G1" };
            ctx.Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        const string documents = CustomsTestSupport.Root + "/master-data/document-types";

        using var listed = await client.GetAtAsync(documents + "?search=g1");
        using var changed = await client.PutJsonAsync($"{documents}/{id}", new { name_en = "Mine" });
        using var removed = await client.DeleteAtAsync($"{documents}/{id}");

        Assert.True((await listed.DataAsync())[0].GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, changed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, removed.StatusCode);
    }

    /// <summary>A statistical key needs its tariff number; other tables refuse one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MasterData_IsValidated()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsCodesInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PostJsonAsync(CustomsTestSupport.Root + "/master-data/statistical-keys", new { code = "911" });
        using var prohibited = await client.PostJsonAsync(Tariffs, new { code = "1", tariff_code = "2", valid_from = "2026-02-01", valid_to = "2026-01-01" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, prohibited.StatusCode);
    }
}
