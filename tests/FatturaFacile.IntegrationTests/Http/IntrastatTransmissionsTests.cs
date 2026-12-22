// <copyright file="IntrastatTransmissionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The transmissions of the INTRASTAT declarations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatTransmissionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Declarations = IntrastatTestSupport.Declarations;

    /// <summary>A complete declaration gets a file for the Entratel service, is marked as validated, and the attempt is listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmit_BuildsTheFileOfACompleteDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/transmit", new
        {
            file_channel = "entratel",
            customs_section_code = "123456",
            sender_code = "abc12",
            sequence = "02",
            transmission_date = "2026-04-05",
            transmission_channel = "manual",
        });
        using var listed = await client.GetAtAsync($"{Declarations}/{id}/transmissions");
        using var shown = await client.GetAtAsync($"{Declarations}/{id}");

        var transmission = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal("generated", transmission.GetProperty("status").GetString());
        Assert.Equal("manual", transmission.GetProperty("channel").GetString());
        Assert.Equal("ABC12_20260405_02.txt", transmission.GetProperty("file_name").GetString());
        Assert.Equal(64, transmission.GetProperty("content_sha256").GetString()!.Length);
        Assert.Equal(id, transmission.GetProperty("declaration_id").GetString());
        Assert.Equal(JsonValueKind.Null, transmission.GetProperty("detail").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, transmission.GetProperty("attempted_by").ValueKind);
        var rows = (await listed.IntrastatDataAsync()).EnumerateArray().ToList();
        Assert.Single(rows);
        Assert.Equal(transmission.Id(), rows[0].Id());
        var declaration = await shown.IntrastatDataAsync();
        Assert.Equal("validated", declaration.GetProperty("status").GetString());
        Assert.Equal("ABC12_20260405_02.txt", declaration.GetProperty("last_export_file_name").GetString());
        Assert.NotEqual(JsonValueKind.Null, declaration.GetProperty("last_exported_at").ValueKind);
    }

    /// <summary>The file for a customs office is named after the user code and the site, and defaults the sequence and the date.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmit_NamesTheFileForACustomsOffice()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmitCustoms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/transmit", new
        {
            file_channel = "customs",
            user_code = "ab12",
            site_progressive = 7,
            customs_section_code = "1",
            transmission_date = "2026-04-05",
        });
        using var withoutSender = await client.PostJsonAsync($"{Declarations}/{id}/transmit", new { file_channel = "entratel", customs_section_code = "1", transmission_date = "2026-04-05" });

        var transmission = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal("AB12007_20260405_01.txt", transmission.GetProperty("file_name").GetString());
        Assert.Equal("manual", transmission.GetProperty("channel").GetString());
        Assert.Equal("12345678901_20260405_01.txt", (await withoutSender.IntrastatDataAsync(HttpStatusCode.Created)).GetProperty("file_name").GetString());
    }

    /// <summary>A declaration with issues is recorded as a failed attempt and stays what it was.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmit_RecordsAFailedAttemptForAnIncompleteDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmitFailed");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDeclarationAsync();
        for (var line = 0; line < 7; line++)
        {
            _ = await client.CreateLineAsync(id);
        }

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/transmit", new { file_channel = "entratel", customs_section_code = "1", transmission_date = "2026-04-05" });
        using var shown = await client.GetAtAsync($"{Declarations}/{id}");

        var transmission = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal("failed", transmission.GetProperty("status").GetString());
        Assert.Contains("obligated_vat_number", transmission.GetProperty("detail").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("...", transmission.GetProperty("detail").GetString(), StringComparison.Ordinal);
        var declaration = await shown.IntrastatDataAsync();
        Assert.Equal("draft", declaration.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, declaration.GetProperty("last_export_file_name").ValueKind);
        Assert.Single(await factory.ReadTransmissionRowsAsync(Guid.Parse(id)));
    }

    /// <summary>A declaration that was already validated stays validated and keeps its date.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmit_KeepsAValidatedDeclarationValidated()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmitValidated");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();
        using var validated = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });
        var validatedAt = (await validated.IntrastatDataAsync()).GetProperty("validated_at").GetString();

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/transmit", new { file_channel = "entratel", customs_section_code = "1" });
        using var shown = await client.GetAtAsync($"{Declarations}/{id}");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var declaration = await shown.IntrastatDataAsync();
        Assert.Equal("validated", declaration.GetProperty("status").GetString());
        Assert.Equal(validatedAt, declaration.GetProperty("validated_at").GetString());
    }

    /// <summary>The body of a transmission is checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmit_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmitBody");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();
        var path = $"{Declarations}/{id}/transmit";

        using var empty = await client.PostJsonAsync(path, new { });
        using var customs = await client.PostJsonAsync(path, new { file_channel = "customs", customs_section_code = "1" });
        using var formats = await client.PostJsonAsync(path, new
        {
            file_channel = "customs",
            user_code = "abc",
            customs_section_code = "1234567",
            sender_code = "ab-1",
            site_progressive = 1000,
            sequence = "abc",
            transmission_channel = "carrier-pigeon",
            transmission_date = "05/04/2026",
        });
        using var tooLong = await client.PostJsonAsync(path, new { file_channel = "entratel", customs_section_code = "1", sender_code = new string('A', 17) });
        using var nullSection = await client.PostJsonAsync(path, new { file_channel = "entratel", customs_section_code = (string?)null });
        using var nullSite = await client.PostJsonAsync(path, new { file_channel = "customs", user_code = "ab12", customs_section_code = "1", site_progressive = (int?)null });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("file_channel"));
        Assert.True(emptyBody.HasError("customs_section_code"));
        var customsBody = await customs.ReadJsonAsync();
        Assert.True(customsBody.HasError("user_code"));
        Assert.True(customsBody.HasError("site_progressive"));
        var formatBody = await formats.ReadJsonAsync();
        foreach (var key in new[] { "user_code", "customs_section_code", "sender_code", "site_progressive", "sequence", "transmission_channel", "transmission_date" })
        {
            Assert.True(formatBody.HasError(key), key);
        }

        Assert.True((await tooLong.ReadJsonAsync()).HasError("sender_code"));
        Assert.True((await nullSection.ReadJsonAsync()).HasError("customs_section_code"));
        Assert.True((await nullSite.ReadJsonAsync()).HasError("site_progressive"));
        Assert.Empty(await factory.ReadTransmissionRowsAsync(Guid.Parse(id)));
    }

    /// <summary>The attempts are listed latest first, and a declaration without attempts has an empty list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmissions_AreListedLatestFirst()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmissionsList");
        var declaration = await factory.AddDeclarationRowAsync(world.Tenant);
        var empty = await factory.AddDeclarationRowAsync(world.Tenant, d => d.ReferenceNumber = 2);
        var older = await factory.AddTransmissionRowAsync(world.Tenant, declaration, new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc));
        var newer = await factory.AddTransmissionRowAsync(world.Tenant, declaration, new DateTime(2026, 4, 2, 10, 0, 0, DateTimeKind.Utc));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var listed = await client.GetAtAsync($"{Declarations}/{declaration}/transmissions");
        using var none = await client.GetAtAsync($"{Declarations}/{empty}/transmissions");

        var rows = (await listed.IntrastatDataAsync()).EnumerateArray().Select(r => r.Id()).ToArray();
        Assert.Equal([newer.ToString(), older.ToString()], rows);
        Assert.Equal(0, (await none.IntrastatDataAsync()).GetArrayLength());
    }

    /// <summary>A submitted declaration cannot be transmitted again, but its attempts can be read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmit_IsLockedOnceSubmitted()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmitLocked");
        var submitted = await factory.AddDeclarationRowAsync(world.Tenant, d => d.Status = IntrastatDeclarationStatuses.Submitted);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var transmit = await client.PostJsonAsync($"{Declarations}/{submitted}/transmit", new { file_channel = "entratel", customs_section_code = "1" });
        using var listed = await client.GetAtAsync($"{Declarations}/{submitted}/transmissions");

        Assert.Equal("intrastat_declaration_locked", (await transmit.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
    }

    /// <summary>The routes need a session and the module, transmitting needs write access, and another company's declarations are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmissions_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatTransmissionsAccess");
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign);
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { file_channel = "entratel", customs_section_code = "1" };

        using var unauthenticated = await anonymous.GetAtAsync($"{Declarations}/{foreign}/transmissions");
        using var forbidden = await denied.GetAtAsync($"{Declarations}/{foreign}/transmissions");
        using var forbiddenTransmit = await denied.PostJsonAsync($"{Declarations}/{foreign}/transmit", body);
        using var readOnly = await reader.PostJsonAsync($"{Declarations}/{foreign}/transmit", body);
        using var otherList = await owner.GetAtAsync($"{Declarations}/{foreign}/transmissions");
        using var otherTransmit = await owner.PostJsonAsync($"{Declarations}/{foreign}/transmit", body);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenTransmit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTransmit.StatusCode);
    }
}
