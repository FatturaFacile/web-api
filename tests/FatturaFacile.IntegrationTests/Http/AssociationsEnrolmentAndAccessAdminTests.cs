// <copyright file="AssociationsEnrolmentAndAccessAdminTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of public enrolment and reader administration (T2-8).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsEnrolmentAndAccessAdminTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Public = "/api/v1/association-public/enrolment";
    private const string Admin = "/api/v1/associations";

    /// <summary>The form shows its documents, offers its template and hides unknown links.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PublicForm_ShowsAndDownloads()
    {
        var seed = await factory.SeedAssociationAsync();
        using var client = factory.CreateHttpsClient();

        using var show = await client.GetAsync($"{Public}/{seed.FormToken}");
        var data = await show.DataAsync();
        Assert.True(data.GetProperty("is_open").GetBoolean());
        Assert.Equal(2, data.GetProperty("documents").GetArrayLength());

        using var template = await client.GetAsync($"{Public}/{seed.FormToken}/documents/{seed.TemplateDocumentId}");
        Assert.Equal(HttpStatusCode.OK, template.StatusCode);
        using var noTemplate = await client.GetAsync($"{Public}/{seed.FormToken}/documents/{seed.RequiredDocumentId}");
        Assert.Equal(HttpStatusCode.NotFound, noTemplate.StatusCode);
        using var unknown = await client.GetAsync($"{Public}/unknown");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var untracked = await client.GetAsync($"{Public}/{seed.FormToken}/applications/unknown");
        Assert.Equal(HttpStatusCode.NotFound, untracked.StatusCode);
    }

    /// <summary>Applications are validated, approved automatically or left to the board, and never tell who is known.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PublicForm_Submits()
    {
        var seed = await factory.SeedAssociationAsync();
        using var client = factory.CreateHttpsClient();

        using var closed = await SubmitAsync(client, seed.ClosedFormToken, Person("AAA1", "1990-01-01"));
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);

        using var noFile = await SubmitAsync(client, seed.FormToken, Person("AAA1", "1990-01-01"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);

        var minorBirth = DateTime.UtcNow.AddYears(-10).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using var noGuardian = await SubmitAsync(client, seed.BoardFormToken, Person("AAA2", minorBirth));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noGuardian.StatusCode);

        var minor = Person("AAA2", minorBirth);
        minor["guardian_first_name"] = "Anna";
        minor["guardian_last_name"] = "Rossi";
        minor["guardian_email"] = "anna@example.com";
        using var pending = await SubmitAsync(client, seed.BoardFormToken, minor);
        Assert.Equal(HttpStatusCode.Created, pending.StatusCode);
        Assert.Equal("submitted", await TrackAsync(client, seed.BoardFormToken, pending));

        using var approved = await SubmitAsync(client, seed.FormToken, Person("AAA3", "1990-01-01"), seed.RequiredDocumentId);
        Assert.Equal(HttpStatusCode.Created, approved.StatusCode);
        Assert.Equal("approved", await TrackAsync(client, seed.FormToken, approved));

        using var known = await SubmitAsync(client, seed.FormToken, Person("aaa3", "1990-01-01"), seed.RequiredDocumentId);
        Assert.Equal(HttpStatusCode.Created, known.StatusCode);
        Assert.Equal("submitted", await TrackAsync(client, seed.FormToken, known));
    }

    /// <summary>Readers are managed by writers only and stay inside their company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AccessAdmin_EnforcesAccessAndTenant()
    {
        var seed = await factory.SeedAssociationAsync();
        var other = await factory.SeedAssociationAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var unauthorized = await anonymous.GetAsync($"{Admin}/access-devices");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        using var reader = await factory.CreateBearerClientAsync(seed.World.ReaderEmail);
        using var forbidden = await reader.PostAsJsonAsync($"{Admin}/access-devices", new { area_id = seed.AreaId, name = "Gate" });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var occupancy = await reader.GetAsync($"{Admin}/access-areas/{seed.AreaId}/occupancy");
        Assert.Equal(1, (await occupancy.DataAsync()).GetProperty("occupancy").GetInt32());

        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        using var foreignArea = await owner.PostAsJsonAsync($"{Admin}/access-devices", new { area_id = other.AreaId, name = "Gate" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignArea.StatusCode);
        using var foreignOccupancy = await owner.GetAsync($"{Admin}/access-areas/{other.AreaId}/occupancy");
        Assert.Equal(HttpStatusCode.NotFound, foreignOccupancy.StatusCode);

        using var created = await owner.PostAsJsonAsync($"{Admin}/access-devices", new { area_id = seed.AreaId, name = "Gate" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var device = await created.DataAsync(HttpStatusCode.Created);
        Assert.Equal(48, device.GetProperty("secret").GetString()!.Length);

        using var list = await owner.GetAsync($"{Admin}/access-devices");
        var rows = await list.DataAsync();
        Assert.Equal(1, rows.GetArrayLength());
        Assert.False(rows[0].TryGetProperty("secret_hash", out _));

        using var deactivated = await owner.PostAsync($"{Admin}/access-devices/{device.GetProperty("id").GetString()}/deactivate", content: null);
        Assert.False((await deactivated.DataAsync()).GetProperty("is_active").GetBoolean());
        using var missing = await owner.PostAsync($"{Admin}/access-devices/{Guid.NewGuid()}/deactivate", content: null);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static Dictionary<string, string> Person(string taxCode, string birthDate) => new(StringComparer.Ordinal)
    {
        ["first_name"] = "Mara",
        ["last_name"] = "Rossi",
        ["email"] = "mara@example.com",
        ["birth_date"] = birthDate,
        ["tax_code"] = taxCode,
        ["privacy_accepted"] = "1",
        ["extra[size]"] = "M",
    };

    private static async Task<HttpResponseMessage> SubmitAsync(HttpClient client, string token, Dictionary<string, string> fields, Guid? documentId = null)
    {
        using var content = new MultipartFormDataContent();
        foreach (var (key, value) in fields)
        {
            content.Add(new StringContent(value), key);
        }

        if (documentId is { } id)
        {
            var file = new ByteArrayContent("%PDF-1.4 certificate"u8.ToArray());
            file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            content.Add(file, $"documents[{id}]", "certificate.pdf");
        }

        return await client.PostAsync($"{Public}/{token}", content);
    }

    private static async Task<string?> TrackAsync(HttpClient client, string token, HttpResponseMessage submitted)
    {
        var code = (await submitted.DataAsync(HttpStatusCode.Created)).GetProperty("tracking_code").GetString();
        using var response = await client.GetAsync($"{Public}/{token}/applications/{code}");
        return (await response.DataAsync()).GetProperty("status").GetString();
    }
}
