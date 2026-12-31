// <copyright file="HumanResourcesPersonnelFileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Emergency contacts, residence permits and the personnel file over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesPersonnelFileTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Employees = "/api/v1/hr/employees";
    private const string Documents = "/api/v1/hr/employee-documents";

    /// <summary>Emergency contacts are numbered, changed, checked and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EmergencyContacts_AreManaged()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrContacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = await HireAsync(client, null);
        var contacts = $"{item}/emergency-contacts";

        var first = await client.CreateAsync(contacts, new { name = "Eva", phone = "+39 333 1", alternate_phone = "+39 333 2", email = "eva@example.test" });
        var second = await client.CreateAsync(contacts, new { name = "Leo", phone = "+39 333 3" });
        using var invalid = await client.PostAsJsonAsync(contacts, new { email = "nope", priority = 100, relationship = new string('x', 81) });
        using var denied = await reader.PostAsJsonAsync(contacts, new { name = "x", phone = "1" });
        using var changed = await client.PutAsJsonAsync($"{contacts}/{first.Id()}", new { priority = 5, alternate_phone = (string?)null, relationship = "sister" });
        using var blank = await client.PutAsJsonAsync($"{contacts}/{first.Id()}", new { name = (string?)null });
        using var listed = await client.GetAtAsync(contacts);
        using var deleted = await client.DeleteAtAsync($"{contacts}/{second.Id()}");
        using var gone = await client.DeleteAtAsync($"{contacts}/{second.Id()}");
        using var unknown = await client.PutAsJsonAsync($"{contacts}/{Guid.NewGuid()}", new { });
        using var noEmployee = await client.GetAtAsync($"{Employees}/{Guid.NewGuid()}/emergency-contacts");

        Assert.Equal(1, first.GetProperty("priority").GetInt32());
        Assert.Equal(2, second.GetProperty("priority").GetInt32());
        Assert.Equal("+39 333 1", first.GetProperty("phone").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "name", "phone", "email", "priority", "relationship" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Leo", rows[0].GetProperty("name").GetString());
        Assert.Equal("sister", rows[1].GetProperty("relationship").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noEmployee.StatusCode);
    }

    /// <summary>Residence permits need their dates unless they never expire and are refused for EU citizens.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ResidencePermits_AreManaged()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrPermits");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await HireAsync(client, null);
        var european = await HireAsync(client, citizen: true, email: "eu@example.test");
        var permits = $"{item}/residence-permits";

        var permit = await client.CreateAsync(permits, new { permit_type = "study", permit_number = "AB123", issued_on = "2020-01-01", expires_on = "2021-01-01" });
        var permanent = await client.CreateAsync(permits, new { permit_type = "eu_long_term" });
        using var undated = await client.PostAsJsonAsync(permits, new { permit_type = "employment" });
        using var invalid = await client.PostAsJsonAsync(permits, new { permit_type = "x", issued_on = "2026-02-01", expires_on = "2026-01-01", renewal_requested = true });
        using var refused = await client.PostAsJsonAsync($"{european}/residence-permits", new { permit_type = "eu_long_term" });
        using var changed = await client.PutAsJsonAsync($"{permits}/{permit.Id()}", new { renewal_requested = true, renewal_requested_on = "2020-12-01", notes = "sent" });
        using var listed = await client.GetAtAsync(permits);
        using var deleted = await client.DeleteAtAsync($"{permits}/{permanent.Id()}");
        using var unknown = await client.DeleteAtAsync($"{permits}/{Guid.NewGuid()}");
        using var unknownChange = await client.PutAsJsonAsync($"{permits}/{Guid.NewGuid()}", new { });

        Assert.True(permit.GetProperty("is_expired").GetBoolean());
        Assert.Equal("AB123", permit.GetProperty("permit_number").GetString());
        Assert.False(permanent.GetProperty("is_expired").GetBoolean());
        var missing = await undated.ReadJsonAsync();
        Assert.True(missing.HasError("issued_on") && missing.HasError("expires_on"));
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "permit_type", "expires_on", "renewal_requested_on" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownChange.StatusCode);
    }

    /// <summary>A contract is uploaded, versioned, downloaded and kept; another document can be removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PersonnelFile_IsUploaded_Versioned_Downloaded_AndProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrDocuments");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = await HireAsync(client, null);
        var files = $"{item}/documents";

        using var created = await UploadAsync(client, files, "contract.pdf", "%PDF-1.7 one", ("document_type", "contract"), ("title", "Contract"), ("contains_health_data", "1"), ("is_confidential", "0"));
        var contract = (await created.ReadJsonAsync()).GetProperty("data");
        using var note = await UploadAsync(client, files, "note.txt", "hello", ("document_type", "other"), ("title", "Note"), ("retention_until", "2100-01-01"));
        var noteId = (await note.ReadJsonAsync()).GetProperty("data").Id();
        using var invalid = await UploadAsync(client, files, "fake.pdf", "not a pdf", ("document_type", "x"), ("issue_date", "2026-02-01"), ("expiry_date", "2026-01-01"), ("retention_until", "2000-01-01"));
        using var tooShort = await UploadAsync(client, files, "slip.pdf", "%PDF", ("document_type", "payslip"), ("title", "Slip"), ("retention_until", "2027-01-01"));
        using var noFile = await client.PostAsync(new Uri(files, UriKind.Relative), new MultipartFormDataContent { { new StringContent("other"), "document_type" } });
        using var denied = await UploadAsync(reader, files, "note.txt", "x", ("document_type", "other"), ("title", "Note"));
        using var version = await UploadAsync(client, $"{Documents}/{contract.Id()}/versions", "contract-v2.pdf", "%PDF-1.7 two");
        var second = (await version.ReadJsonAsync()).GetProperty("data");
        using var stale = await UploadAsync(client, $"{Documents}/{contract.Id()}/versions", "v3.pdf", "%PDF");
        using var notVersioned = await UploadAsync(client, $"{Documents}/{noteId}/versions", "v2.pdf", "%PDF");
        using var versions = await client.GetAtAsync($"{Documents}/{second.Id()}/versions");
        using var listed = await client.GetAtAsync(files);
        using var download = await client.GetAtAsync($"{Documents}/{contract.Id()}/download");
        using var inline = await client.GetAtAsync($"{Documents}/{second.Id()}/download?inline=true");
        using var keptOld = await client.DeleteAtAsync($"{Documents}/{contract.Id()}");
        using var keptNew = await client.DeleteAtAsync($"{Documents}/{second.Id()}");
        using var removed = await client.DeleteAtAsync($"{Documents}/{noteId}");
        using var gone = await client.GetAtAsync($"{Documents}/{noteId}/download");
        using var noEmployee = await client.GetAtAsync($"{Employees}/{Guid.NewGuid()}/documents");

        Assert.True(contract.GetProperty("is_confidential").GetBoolean());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "file", "document_type", "title", "expiry_date", "retention_until" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooShort.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(2, second.GetProperty("version").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stale.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notVersioned.StatusCode);
        Assert.Equal(2, (await versions.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("%PDF-1.7 one", await download.Content.ReadAsStringAsync());
        Assert.Equal("inline", inline.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, keptOld.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, keptNew.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noEmployee.StatusCode);
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string path, string fileName, string content, params (string Name, string Value)[] fields)
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(content)), "file", fileName } };
        foreach (var (name, value) in fields)
        {
            form.Add(new StringContent(value), name);
        }

        return await client.PostAsync(new Uri(path, UriKind.Relative), form);
    }

    private static async Task<string> HireAsync(HttpClient client, bool? citizen, string email = "ada@example.test")
    {
        var hired = await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = email, base_annual_salary = 52000, hire_date = "2026-01-01" });
        var item = $"{Employees}/{hired.Id()}";
        if (citizen is not null)
        {
            // Hiring does not take the citizenship flag: it is recorded on the employee
            using var updated = await client.PutAsJsonAsync(item, new { is_eu_eea_ch_citizen = citizen });
            Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        }

        return item;
    }
}
