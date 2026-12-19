// <copyright file="HumanResourcesRecruitingEmailTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The recruiting e-mail templates over HTTP: defaults, filters, writing, replacing and validation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesRecruitingEmailTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Templates = "/api/v1/hr/recruiting/email-templates";

    /// <summary>The defaults are listed for every stage and locale, filtered by the query, until the company writes its own.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreListed_WithDefaults_AndFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrRecruitingList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var all = await owner.GetAtAsync(Templates);
        var data = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(35, data.GetArrayLength());
        Assert.Equal("applied", data[0].GetProperty("stage").GetString());
        Assert.Equal("it-CH", data[0].GetProperty("locale").GetString());
        Assert.All(data.EnumerateArray(), x => Assert.True(x.GetProperty("is_default").GetBoolean()));
        Assert.All(data.EnumerateArray(), x => Assert.True(x.GetProperty("is_enabled").GetBoolean()));
        Assert.Contains("{{job_title}}", data[0].GetProperty("body").GetString(), StringComparison.Ordinal);

        using var hired = await owner.GetAtAsync($"{Templates}?stage=hired");
        using var one = await owner.GetAtAsync($"{Templates}?stage=hired&locale=en");
        using var unknownStage = await owner.GetAtAsync($"{Templates}?stage=bogus");
        using var unknownLocale = await owner.GetAtAsync($"{Templates}?stage=applied&locale=xx");
        using var denied = await reader.GetAtAsync(Templates);
        Assert.Equal(5, (await hired.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var single = (await one.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, single.GetArrayLength());
        Assert.StartsWith("Dear", single[0].GetProperty("body").GetString(), StringComparison.Ordinal);
        Assert.Equal(35, (await unknownStage.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(5, (await unknownLocale.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>A template is written, replaced in place, validated and refused for an unknown stage or locale.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreWritten_Replaced_AndValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrRecruitingWrite");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var written = await owner.PutAsJsonAsync($"{Templates}/applied/en", new { subject = "Thanks", body = "We got it.", is_enabled = false });
        var writtenBody = (await written.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, written.StatusCode);
        Assert.Equal("applied", writtenBody.GetProperty("stage").GetString());
        Assert.Equal("en", writtenBody.GetProperty("locale").GetString());
        Assert.False(writtenBody.GetProperty("is_default").GetBoolean());
        Assert.False(writtenBody.GetProperty("is_enabled").GetBoolean());

        using var replaced = await owner.PutAsJsonAsync($"{Templates}/applied/en", new { subject = "Thanks again", body = "We got it twice.", is_enabled = true });
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        using var listed = await owner.GetAtAsync($"{Templates}?stage=applied&locale=en");
        var stored = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, stored.GetArrayLength());
        Assert.Equal("Thanks again", stored[0].GetProperty("subject").GetString());
        Assert.True(stored[0].GetProperty("is_enabled").GetBoolean());
        Assert.False(stored[0].GetProperty("is_default").GetBoolean());
        using var others = await owner.GetAtAsync($"{Templates}?stage=applied");
        Assert.Equal(1, (await others.ReadJsonAsync()).GetProperty("data").EnumerateArray().Count(x => !x.GetProperty("is_default").GetBoolean()));

        using var empty = await owner.PutAsJsonAsync($"{Templates}/applied/de-CH", new { });
        using var tooLong = await owner.PutAsJsonAsync($"{Templates}/applied/de-CH", new { subject = new string('s', 256), body = new string('b', 20_001), is_enabled = true });
        using var wrongTypes = await owner.PutAsJsonAsync($"{Templates}/applied/de-CH", new { subject = 5, body = 6, is_enabled = "maybe" });
        using var unknownStage = await owner.PutAsJsonAsync($"{Templates}/bogus/en", new { subject = "S", body = "B", is_enabled = true });
        using var unknownLocale = await owner.PutAsJsonAsync($"{Templates}/applied/xx", new { subject = "S", body = "B", is_enabled = true });
        using var invalidFirst = await owner.PutAsJsonAsync($"{Templates}/bogus/en", new { });
        using var denied = await reader.PutAsJsonAsync($"{Templates}/applied/en", new { subject = "S", body = "B", is_enabled = true });
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "subject", "body", "is_enabled" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var longErrors = await tooLong.ReadJsonAsync();
        Assert.True(longErrors.HasError("subject"));
        Assert.True(longErrors.HasError("body"));
        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "subject", "body", "is_enabled" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownStage.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLocale.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidFirst.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }
}
