// <copyright file="EsterometroSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The settings of the self-invoices of the esterometro module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EsterometroSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = EsterometroTestSupport.Root + "/settings";

    /// <summary>A company that never saved its settings gets the defaults, then its own values.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_StartWithTheDefaultsAndKeepWhatWasSaved()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clearing = Guid.NewGuid();

        using var defaults = await client.GetAtAsync(Settings);
        using var first = await client.PutJsonAsync(Settings, new
        {
            auto_generate_mode = "manual",
            auto_post_vat_registers = false,
            auto_post_journal = "0",
            sales_vat_section_code = "VEN-X",
            purchase_vat_section_code = "ACQ-X",
            numbering_prefix = "SI-",
            numbering_padding = 6,
            default_recipient_code = "abcdefg",
            use_tenant_sdi_code = false,
            signature_format = "cades",
            clearing_account_id = clearing,
            non_deductible_account_id = clearing,
        });
        using var partial = await client.PutJsonAsync(Settings, new { numbering_padding = 4, clearing_account_id = (Guid?)null });
        using var saved = await client.GetAtAsync(Settings);

        var initial = await defaults.DataAsync();
        Assert.True(initial.GetProperty("id").ValueKind == JsonValueKind.Null || !initial.TryGetProperty("id", out _));
        Assert.Equal("auto_draft", initial.GetProperty("auto_generate_mode").GetString());
        Assert.True(initial.GetProperty("auto_post_vat_registers").GetBoolean());
        Assert.Equal("VEN-AUT", initial.GetProperty("sales_vat_section_code").GetString());
        Assert.Equal("ACQ-RC", initial.GetProperty("purchase_vat_section_code").GetString());
        Assert.Equal("AF-", initial.GetProperty("numbering_prefix").GetString());
        Assert.Equal(5, initial.GetProperty("numbering_padding").GetInt32());
        Assert.Equal("0000000", initial.GetProperty("default_recipient_code").GetString());
        Assert.Equal("none", initial.GetProperty("signature_format").GetString());
        var created = await first.DataAsync();
        Assert.Equal("manual", created.GetProperty("auto_generate_mode").GetString());
        Assert.False(created.GetProperty("auto_post_vat_registers").GetBoolean());
        Assert.False(created.GetProperty("auto_post_journal").GetBoolean());
        Assert.Equal("ABCDEFG", created.GetProperty("default_recipient_code").GetString());
        Assert.Equal(clearing.ToString(), created.GetProperty("clearing_account_id").GetString());
        Assert.NotNull(created.GetProperty("id").GetString());
        var changed = await partial.DataAsync();
        Assert.Equal(4, changed.GetProperty("numbering_padding").GetInt32());
        Assert.Equal("SI-", changed.GetProperty("numbering_prefix").GetString());
        Assert.Equal(created.GetProperty("id").GetString(), changed.GetProperty("id").GetString());
        var final = await saved.DataAsync();
        Assert.Equal("cades", final.GetProperty("signature_format").GetString());
        Assert.True(final.GetProperty("clearing_account_id").ValueKind == JsonValueKind.Null || !final.TryGetProperty("clearing_account_id", out _));
        Assert.Equal(clearing.ToString(), final.GetProperty("non_deductible_account_id").GetString());
    }

    /// <summary>The body of the settings is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreValidated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroSettingsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PutJsonAsync(Settings, new
        {
            auto_generate_mode = "sometimes",
            auto_post_vat_registers = (string?)null,
            sales_vat_section_code = new string('x', 21),
            purchase_vat_section_code = string.Empty,
            numbering_prefix = new string('p', 21),
            numbering_padding = 2,
            default_recipient_code = "short",
            use_tenant_sdi_code = "maybe",
            signature_format = "pgp",
            clearing_account_id = "not-a-uuid",
        });
        using var high = await client.PutJsonAsync(Settings, new { numbering_padding = 9, default_recipient_code = string.Empty, auto_post_journal = (string?)null, use_tenant_sdi_code = (string?)null });
        using var typed = await client.PutJsonAsync(Settings, new { numbering_padding = "wide", non_deductible_account_id = 5 });

        var body = await invalid.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "auto_generate_mode", "auto_post_vat_registers", "sales_vat_section_code", "purchase_vat_section_code", "numbering_prefix", "numbering_padding", "default_recipient_code", "use_tenant_sdi_code", "signature_format", "clearing_account_id" })
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    /// <summary>The settings need the module, writes need write access, and each company has its own.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreProtectedAndTenantIsolated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroSettingsAccess");
        var foreign = await factory.SeedSdiWorldAsync("EsterometroSettingsForeign");
        var deniedEmail = await factory.AddEsterometroDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var theirs = await other.PutJsonAsync(Settings, new { numbering_prefix = "OTHER-" });

        using var unauthenticated = await anonymous.GetAtAsync(Settings);
        using var forbidden = await denied.GetAtAsync(Settings);
        using var forbiddenWrite = await denied.PutJsonAsync(Settings, new { numbering_prefix = "X-" });
        using var read = await reader.GetAtAsync(Settings);
        using var readOnly = await reader.PutJsonAsync(Settings, new { numbering_prefix = "X-" });
        using var mine = await owner.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.OK, theirs.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("AF-", (await mine.DataAsync()).GetProperty("numbering_prefix").GetString());
    }
}
