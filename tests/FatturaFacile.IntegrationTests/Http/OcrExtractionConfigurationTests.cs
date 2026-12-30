// <copyright file="OcrExtractionConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The extraction settings of a company over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OcrExtractionConfigurationTests(OcrExtractionFactory factory) : IClassFixture<OcrExtractionFactory>
{
    private const string Route = OcrTestSupport.Inbox + "/configuration";

    /// <summary>The first read creates the settings with a stable inbound address and the list of engines.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_CreatesTheDefaults()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrConfigShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var first = await owner.GetAtAsync(Route);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var address = data.GetProperty("inbound_email_address").GetString()!;
        using var second = await owner.GetAtAsync(Route);

        // The settings belong to owners and administrators
        using var refused = await reader.GetAtAsync(Route);

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal("native", data.GetProperty("primary_provider").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fallback_provider").ValueKind);
        Assert.Equal(95m, data.GetProperty("auto_confirm_confidence_threshold").GetDecimal());
        Assert.False(data.GetProperty("auto_confirm_enabled").GetBoolean());
        Assert.StartsWith("ocr-", address, StringComparison.Ordinal);
        Assert.EndsWith("@" + OcrExtractionFactory.Domain, address, StringComparison.Ordinal);
        Assert.Equal(address, (await second.ReadJsonAsync()).GetProperty("data").GetProperty("inbound_email_address").GetString());
        var providers = data.GetProperty("providers").EnumerateArray().ToDictionary(p => p.GetProperty("name").GetString()!, p => p.GetProperty("available").GetBoolean());
        Assert.True(providers["native"]);
        Assert.True(providers["tesseract"]);
        Assert.False(providers["aws_textract"]);
    }

    /// <summary>The settings are saved, the API key is protected and never returned, and an absent key is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_SavesTheSettings()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrConfigUpdate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var settings = new Dictionary<string, object> { ["tesseract"] = new { endpoint = "https://ocr.test", model = "m", api_key = "secret", languages = "ita+deu" } };

        using var saved = await owner.PutAsJsonAsync(Route, new { primary_provider = "tesseract", fallback_provider = "native", provider_settings = settings, auto_confirm_confidence_threshold = 90, auto_confirm_enabled = true });
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        var kept = new Dictionary<string, object> { ["tesseract"] = new { endpoint = "https://ocr.test/v2" } };
        using var keep = await owner.PutAsJsonAsync(Route, new { primary_provider = "tesseract", provider_settings = kept });
        var afterKeep = (await keep.ReadJsonAsync()).GetProperty("data");
        var cleared = new Dictionary<string, object?> { ["tesseract"] = new { api_key = string.Empty } };
        using var clear = await owner.PutAsJsonAsync(Route, new { primary_provider = "native", provider_settings = cleared });
        var afterClear = (await clear.ReadJsonAsync()).GetProperty("data");
        using var untouched = await owner.PutAsJsonAsync(Route, new { primary_provider = "native" });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var tesseract = data.GetProperty("provider_settings").GetProperty("tesseract");
        Assert.Equal("https://ocr.test", tesseract.GetProperty("endpoint").GetString());
        Assert.True(tesseract.GetProperty("api_key_set").GetBoolean());
        Assert.False(tesseract.TryGetProperty("api_key", out _));
        Assert.Equal("native", data.GetProperty("fallback_provider").GetString());
        Assert.Equal(90m, data.GetProperty("auto_confirm_confidence_threshold").GetDecimal());
        Assert.True(data.GetProperty("auto_confirm_enabled").GetBoolean());
        Assert.True(afterKeep.GetProperty("provider_settings").GetProperty("tesseract").GetProperty("api_key_set").GetBoolean());
        Assert.Equal(JsonValueKind.Null, afterKeep.GetProperty("provider_settings").GetProperty("tesseract").GetProperty("model").ValueKind);
        Assert.Equal(90m, afterKeep.GetProperty("auto_confirm_confidence_threshold").GetDecimal());
        Assert.False(afterClear.GetProperty("provider_settings").GetProperty("tesseract").GetProperty("api_key_set").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        var shown = (await (await owner.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data");
        Assert.True(shown.GetProperty("provider_settings").TryGetProperty("tesseract", out _));
    }

    /// <summary>The settings are checked and are reserved to the roles that write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrConfigRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var bad = new object[]
        {
            new { },
            new { primary_provider = "x" },
            new { primary_provider = 4 },
            new { primary_provider = "native", fallback_provider = "x" },
            new { primary_provider = "native", fallback_provider = "native" },
            new { primary_provider = "native", auto_confirm_confidence_threshold = 20 },
            new { primary_provider = "native", auto_confirm_confidence_threshold = "x" },
            new { primary_provider = "native", auto_confirm_enabled = "maybe" },
            new { primary_provider = "native", provider_settings = "x" },
            new { primary_provider = "native", provider_settings = new Dictionary<string, object> { ["bogus"] = new { } } },
            new { primary_provider = "native", provider_settings = new Dictionary<string, object> { ["tesseract"] = new { endpoint = "ftp://x", languages = "ITA", model = 5 } } },
        };
        foreach (var body in bad)
        {
            using var response = await owner.PutAsJsonAsync(Route, body);
            Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, JsonSerializer.Serialize(body));
        }

        using var readOnly = await reader.PutAsJsonAsync(Route, new { primary_provider = "native" });
        using var denied = await member.GetAtAsync(Route);
        using var deniedWrite = await member.PutAsJsonAsync(Route, new { primary_provider = "native" });
        using var unauthorized = await anonymous.GetAtAsync(Route);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
