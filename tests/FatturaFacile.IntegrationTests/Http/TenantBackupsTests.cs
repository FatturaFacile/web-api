// <copyright file="TenantBackupsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TenantBackups;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The manual backups of the data of a tenant: creation, listing, download, deletion, restore and the checks of an uploaded archive.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TenantBackupsTests(SystemApiFactory factory) : IClassFixture<SystemApiFactory>
{
    private const string Root = "/api/v1/system/backups";
    private const string Contacts = "/api/v1/crm/contacts";

    [Fact]
    public async Task Lifecycle_CreatesListsShowsDownloadsAndDeletesABackup()
    {
        var world = await factory.SeedCatalogWorldAsync("SysLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, new { });
        var backup = (await created.ReadJsonAsync()).GetProperty("data");
        var id = backup.Id();
        using var listed = await client.GetAtAsync(Root);
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        using var status = await client.GetAtAsync($"{Root}/status");
        using var download = await client.GetAtAsync($"{Root}/{id}/download");
        var bytes = await download.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.Accepted, created.StatusCode);
        Assert.Equal("completed", backup.GetProperty("status").GetString());
        Assert.True(backup.GetProperty("file_size_bytes").GetInt64() > 0);
        Assert.Equal(world.Owner.ToString("D"), backup.GetProperty("requested_by").GetString());
        Assert.EndsWith("/download", backup.GetProperty("download_url").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").Id());
        var state = (await status.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("ok", state.GetProperty("state").GetString());
        Assert.Equal(1, state.GetProperty("completed_count").GetInt32());
        Assert.Equal(0, state.GetProperty("pending").GetInt32());
        Assert.True(state.GetProperty("encrypted").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/zip", download.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("backup-", (download.Content.Headers.ContentDisposition?.FileNameStar ?? download.Content.Headers.ContentDisposition?.FileName)?.Trim((char)34), StringComparison.Ordinal);
        AssertValidArchive(bytes, world.Tenant);

        var stored = Directory.GetFiles(Path.Combine(factory.BackupDirectory, world.Tenant.ToString("D")));
        Assert.Single(stored);
        Assert.True((await File.ReadAllBytesAsync(stored[0])).AsSpan().StartsWith("FFBK1\n"u8));

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        using var goneDownload = await client.GetAtAsync($"{Root}/{id}/download");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, goneDownload.StatusCode);
        Assert.Empty(Directory.GetFiles(Path.Combine(factory.BackupDirectory, world.Tenant.ToString("D"))));
    }

    [Fact]
    public async Task List_PagesAndFiltersByTheGridParameters()
    {
        var world = await factory.SeedCatalogWorldAsync("SysGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await CreateBackupAsync(client);
        await AddBackupAsync(world.Tenant, TenantBackupStatuses.Failed);

        using var page = await client.GetAtAsync($"{Root}?per_page=1&page=1");
        using var failed = await client.GetAtAsync($"{Root}?filter[status][]=failed");
        using var values = await client.GetAtAsync($"{Root}?grid_values=status");

        var first = await page.ReadJsonAsync();
        Assert.Equal(1, first.GetProperty("data").GetArrayLength());
        Assert.Equal(2, first.GetProperty("meta").GetProperty("total").GetInt32());
        var onlyFailed = (await failed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, onlyFailed.GetArrayLength());
        Assert.Equal("failed", onlyFailed[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Retention_KeepsOnlyTheConfiguredNumberOfBackups()
    {
        var world = await factory.SeedCatalogWorldAsync("SysRetention");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await CreateBackupAsync(client);
        var second = await CreateBackupAsync(client);
        var third = await CreateBackupAsync(client);
        using var listed = await client.GetAtAsync(Root);
        using var oldest = await client.GetAtAsync($"{Root}/{first}");

        var ids = (await listed.ReadJsonAsync()).Strings("id");
        Assert.Equal(2, ids.Length);
        Assert.Contains(second, ids);
        Assert.Contains(third, ids);
        Assert.Equal(HttpStatusCode.NotFound, oldest.StatusCode);
        Assert.Equal(2, Directory.GetFiles(Path.Combine(factory.BackupDirectory, world.Tenant.ToString("D"))).Length);
    }

    [Fact]
    public async Task Restore_ReplacesTheDataOfTheTenant_AfterASafetySnapshot()
    {
        var world = await factory.SeedCatalogWorldAsync("SysRestore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var kept = (await client.CreateAsync(Contacts, Customer("Kept"))).Id();
        var backup = await CreateBackupAsync(client);
        var dropped = (await client.CreateAsync(Contacts, Customer("Dropped"))).Id();

        using var restored = await client.PostAsJsonAsync($"{Root}/{backup}/restore", new { });
        var summary = (await restored.ReadJsonAsync()).GetProperty("data");
        using var contacts = await client.GetAtAsync(Contacts);
        using var backups = await client.GetAtAsync(Root);
        var afterwards = (await client.CreateAsync(Contacts, Customer("After"))).Id();

        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
        Assert.True(summary.GetProperty("tables").GetInt32() > 0);
        Assert.True(summary.GetProperty("rows").GetInt32() > 0);
        Assert.Equal(0, summary.GetProperty("skipped_rows").GetInt32());
        var ids = (await contacts.ReadJsonAsync()).Strings("id");
        Assert.Contains(kept, ids);
        Assert.DoesNotContain(dropped, ids);
        var safety = summary.GetProperty("safety_backup_id").GetString();
        var listedIds = (await backups.ReadJsonAsync()).Strings("id");
        Assert.Contains(safety, listedIds);
        Assert.False(string.IsNullOrEmpty(afterwards));
    }

    [Fact]
    public async Task RestoreUpload_ReplacesTheDataOfTheTenant_FromADownloadedBackup()
    {
        var world = await factory.SeedCatalogWorldAsync("SysUpload");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var kept = (await client.CreateAsync(Contacts, Customer("Kept"))).Id();
        var backup = await CreateBackupAsync(client);
        var dropped = (await client.CreateAsync(Contacts, Customer("Dropped"))).Id();
        using var download = await client.GetAtAsync($"{Root}/{backup}/download");
        var zip = await download.Content.ReadAsByteArrayAsync();

        using var restored = await UploadAsync(client, zip, "backup.zip");
        using var contacts = await client.GetAtAsync(Contacts);

        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
        var ids = (await contacts.ReadJsonAsync()).Strings("id");
        Assert.Contains(kept, ids);
        Assert.DoesNotContain(dropped, ids);
    }

    [Fact]
    public async Task RestoreUpload_AcceptsTheEncryptedArchiveAsStored()
    {
        var world = await factory.SeedCatalogWorldAsync("SysUploadEnc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateBackupAsync(client);
        var stored = Directory.GetFiles(Path.Combine(factory.BackupDirectory, world.Tenant.ToString("D")))[0];

        using var restored = await UploadAsync(client, await File.ReadAllBytesAsync(stored), "stored.zip");

        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
    }

    [Fact]
    public async Task RestoreUpload_RefusesAMissingFile_AndOneThatIsNotAZip()
    {
        var world = await factory.SeedCatalogWorldAsync("SysUploadBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var none = await client.PostAsync(new Uri($"{Root}/restore-upload", UriKind.Relative), new MultipartFormDataContent().Readable());
        using var text = await UploadAsync(client, "hello"u8.ToArray(), "backup.txt");
        using var empty = await UploadAsync(client, [], "backup.zip");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.True((await text.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
    }

    [Fact]
    public async Task RestoreUpload_RefusesAnAlteredArchive_AndChangesNothing()
    {
        var world = await factory.SeedCatalogWorldAsync("SysTamper");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var backup = await CreateBackupAsync(client);
        var survivor = (await client.CreateAsync(Contacts, Customer("Survivor"))).Id();
        using var download = await client.GetAtAsync($"{Root}/{backup}/download");
        var zip = await download.Content.ReadAsByteArrayAsync();
        var data = BackupArchiveForge.Read(zip, "data.json");
        var manifest = BackupArchiveForge.Read(zip, "manifest.json");

        var damagedData = BackupArchiveForge.Replace(zip, "data.json", [.. data, .. " "u8.ToArray()]);
        var damagedManifest = BackupArchiveForge.Replace(zip, "manifest.json", [.. manifest, .. " "u8.ToArray()]);
        var unsigned = BackupArchiveForge.Remove(zip, "manifest.sig");
        var foreignSignature = BackupArchiveForge.Replace(zip, "manifest.sig", "garbage"u8.ToArray());

        Assert.Equal("backup_checksum_mismatch", await CodeOfAsync(client, damagedData));
        Assert.Equal("backup_invalid_signature", await CodeOfAsync(client, damagedManifest));
        Assert.Equal("backup_unsigned_archive", await CodeOfAsync(client, unsigned));
        Assert.Equal("backup_invalid_signature", await CodeOfAsync(client, foreignSignature));
        Assert.Equal("backup_unreadable_archive", await CodeOfAsync(client, "not a zip at all"u8.ToArray()));
        using var contacts = await client.GetAtAsync(Contacts);
        Assert.Contains(survivor, (await contacts.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task RestoreUpload_RefusesTheArchiveOfAnotherTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("SysOwn");
        var other = await factory.SeedCatalogWorldAsync("SysOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var theirs = await CreateBackupAsync(stranger);
        using var download = await stranger.GetAtAsync($"{Root}/{theirs}/download");
        var zip = await download.Content.ReadAsByteArrayAsync();

        Assert.Equal("backup_tenant_mismatch", await CodeOfAsync(client, zip));
        using var theirShown = await client.GetAtAsync($"{Root}/{theirs}");
        using var theirRestore = await client.PostAsJsonAsync($"{Root}/{theirs}/restore", new { });
        Assert.Equal(HttpStatusCode.NotFound, theirShown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, theirRestore.StatusCode);
    }

    [Fact]
    public async Task RestoreUpload_ChecksTheManifestTheDataAndTheirAgreement()
    {
        var world = await factory.SeedCatalogWorldAsync("SysForged");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var protector = factory.Services.GetRequiredService<IBackupArchiveProtector>();
        var tenant = world.Tenant;
        var emptyData = BackupArchiveForge.Data("contacts", ["id"], []);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal) { ["contacts"] = 0 };

        byte[] Forge(string? manifest, string? data) => BackupArchiveForge.Zip(protector, manifest, data);

        Assert.Equal("backup_missing_manifest", await CodeOfAsync(client, Forge(null, emptyData)));
        Assert.Equal("backup_invalid_manifest", await CodeOfAsync(client, Forge("{not json", emptyData)));
        Assert.Equal("backup_invalid_manifest", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, emptyData, counts, formatVersion: 99), emptyData)));
        Assert.Equal("backup_invalid_manifest", await CodeOfAsync(client, Forge(/*lang=json,strict*/ "{\"format_version\":1}", emptyData)));
        Assert.Equal("backup_tenant_mismatch", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(Guid.NewGuid(), emptyData, counts), emptyData)));
        Assert.Equal("backup_missing_data", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, emptyData, counts), null)));
        Assert.Equal("backup_checksum_mismatch", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, emptyData, counts, checksum: "00"), emptyData)));
        Assert.Equal("backup_count_mismatch", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, emptyData, new Dictionary<string, int>(StringComparer.Ordinal) { ["contacts"] = 5 }), emptyData)));
        Assert.Equal("backup_count_mismatch", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, emptyData), emptyData)));

        var unknown = BackupArchiveForge.Data("no_such_table", ["id"], []);
        var unknownCounts = new Dictionary<string, int>(StringComparer.Ordinal) { ["no_such_table"] = 0 };
        using var unknownResponse = await UploadAsync(client, Forge(BackupArchiveForge.Manifest(tenant, unknown, unknownCounts), unknown), "forged.zip");
        var unknownProblem = await unknownResponse.ReadJsonAsync();
        Assert.Equal("backup_unknown_table", unknownProblem.GetProperty("code").GetString());
        Assert.Contains("no_such_table", unknownProblem.GetProperty("detail").GetString(), StringComparison.Ordinal);

        foreach (var broken in new[]
        {
            "[]",
            "{}",
            /*lang=json,strict*/
            "{\"tables\":[]}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":[]}}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":{\"columns\":[\"id\"],\"rows\":{}}}}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":{\"columns\":[1],\"rows\":[]}}}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":{\"columns\":[\"no_such_column\"],\"rows\":[]}}}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":{\"columns\":[\"id\",\"id\"],\"rows\":[]}}}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":{\"columns\":[\"id\"],\"rows\":[[\"a\",\"b\"]]}}}",
            /*lang=json,strict*/
            "{\"tables\":{\"contacts\":{\"columns\":[\"id\"],\"rows\":[\"a\"]}}}",
            "not json",
        })
        {
            Assert.Equal("backup_invalid_data", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, broken, counts), broken)));
        }

        var foreign = BackupArchiveForge.Data("contacts", ["id", "tenant_id"], [[Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D")]]);
        using var foreignResponse = await UploadAsync(client, Forge(BackupArchiveForge.Manifest(tenant, foreign, new Dictionary<string, int>(StringComparer.Ordinal) { ["contacts"] = 1 }), foreign), "forged.zip");
        var foreignProblem = await foreignResponse.ReadJsonAsync();
        Assert.Equal("backup_foreign_reference", foreignProblem.GetProperty("code").GetString());
        Assert.Contains("contacts", foreignProblem.GetProperty("detail").GetString(), StringComparison.Ordinal);
        var taggedForeign = BackupArchiveForge.Data("contacts", ["id", "tenant_id"], [[Guid.NewGuid().ToString("D"), new { g = Guid.NewGuid().ToString("D") }]]);
        Assert.Equal("backup_foreign_reference", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, taggedForeign, new Dictionary<string, int>(StringComparer.Ordinal) { ["contacts"] = 1 }), taggedForeign)));
        var nullTenant = BackupArchiveForge.Data("contacts", ["id", "tenant_id"], [[Guid.NewGuid().ToString("D"), null]]);
        Assert.Equal("backup_foreign_reference", await CodeOfAsync(client, Forge(BackupArchiveForge.Manifest(tenant, nullTenant, new Dictionary<string, int>(StringComparer.Ordinal) { ["contacts"] = 1 }), nullTenant)));
    }

    [Fact]
    public async Task ABackupThatIsNotUsable_IsRefusedByDownloadRestoreAndDelete()
    {
        var world = await factory.SeedCatalogWorldAsync("SysStates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await AddBackupAsync(world.Tenant, TenantBackupStatuses.Pending);
        var processing = await AddBackupAsync(world.Tenant, TenantBackupStatuses.Processing);
        var completedWithoutFile = await AddBackupAsync(world.Tenant, TenantBackupStatuses.Completed);

        using var notReady = await client.GetAtAsync($"{Root}/{pending}/download");
        using var notRestorable = await client.PostAsJsonAsync($"{Root}/{pending}/restore", new { });
        using var inProgress = await client.DeleteAtAsync($"{Root}/{processing}");
        using var missingFile = await client.GetAtAsync($"{Root}/{completedWithoutFile}/download");
        using var restoreMissingFile = await client.PostAsJsonAsync($"{Root}/{completedWithoutFile}/restore", new { });
        using var deletePending = await client.DeleteAtAsync($"{Root}/{pending}");

        Assert.Equal(HttpStatusCode.Conflict, notReady.StatusCode);
        Assert.Equal("backup_not_ready", (await notReady.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notRestorable.StatusCode);
        Assert.Equal("backup_not_restorable", (await notRestorable.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, inProgress.StatusCode);
        Assert.Equal("backup_in_progress", (await inProgress.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missingFile.StatusCode);
        Assert.Equal("backup_file_missing", (await missingFile.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, restoreMissingFile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deletePending.StatusCode);
    }

    [Fact]
    public async Task Status_ReportsNeverFailingAndStale()
    {
        var never = await factory.SeedCatalogWorldAsync("SysNever");
        var failing = await factory.SeedCatalogWorldAsync("SysFailing");
        var stale = await factory.SeedCatalogWorldAsync("SysStale");
        await AddBackupAsync(failing.Tenant, TenantBackupStatuses.Failed);
        await AddBackupAsync(stale.Tenant, TenantBackupStatuses.Completed, completedAt: DateTime.UtcNow.AddHours(-48));

        Assert.Equal("never", await StateAsync(never.OwnerEmail));
        Assert.Equal("failing", await StateAsync(failing.OwnerEmail));
        Assert.Equal("stale", await StateAsync(stale.OwnerEmail));
    }

    [Fact]
    public async Task Routes_AreGuardedByModuleTenantAndAuthentication()
    {
        var world = await factory.SeedCatalogWorldAsync("SysAccess");
        var other = await factory.SeedCatalogWorldAsync("SysAccessOther");
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "SysReader", TenantRoles.Member, "system.read");
        var (_, blockedEmail) = await factory.AddMemberAsync(world.Tenant, "SysBlocked", TenantRoles.Member, "deny:system");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        using var blocked = await factory.CreateBearerClientAsync(blockedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateBackupAsync(owner);

        Assert.Equal(HttpStatusCode.OK, (await reader.GetAtAsync(Root)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await reader.GetAtAsync($"{Root}/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await reader.GetAtAsync($"{Root}/status")).StatusCode);
        var forbidden = new List<HttpResponseMessage>
        {
            await reader.PostAsJsonAsync(Root, new { }),
            await reader.PostAsJsonAsync($"{Root}/{id}/restore", new { }),
            await reader.DeleteAtAsync($"{Root}/{id}"),
            await reader.PostAsync(new Uri($"{Root}/restore-upload", UriKind.Relative), new MultipartFormDataContent().Readable()),
            await blocked.GetAtAsync(Root),
            await blocked.GetAtAsync($"{Root}/status"),
            await blocked.GetAtAsync($"{Root}/{id}"),
            await blocked.GetAtAsync($"{Root}/{id}/download"),
        };
        var unauthorized = new List<HttpResponseMessage>
        {
            await anonymous.GetAtAsync(Root),
            await anonymous.PostAsJsonAsync(Root, new { }),
            await anonymous.GetAtAsync($"{Root}/{id}/download"),
        };
        using var theirs = await stranger.GetAtAsync($"{Root}/{id}");
        using var theirDownload = await stranger.GetAtAsync($"{Root}/{id}/download");
        using var theirDelete = await stranger.DeleteAtAsync($"{Root}/{id}");
        using var theirList = await stranger.GetAtAsync(Root);

        Assert.All(forbidden, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(unauthorized, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, theirs.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, theirDownload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, theirDelete.StatusCode);
        Assert.Equal(0, (await theirList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        using var untouched = await owner.GetAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        foreach (var response in forbidden.Concat(unauthorized))
        {
            response.Dispose();
        }
    }

    private static Dictionary<string, object?> Customer(string name) =>
        new(StringComparer.Ordinal) { ["type"] = "customer", ["company_name"] = $"{name} {Guid.NewGuid().ToString("N")[..6]}", ["country"] = "CH" };

    private static void AssertValidArchive(byte[] bytes, Guid tenant)
    {
        using var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
        Assert.Equal(["data.json", "manifest.json", "manifest.sig"], [.. zip.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal)]);
        var manifest = JsonDocument.Parse(BackupArchiveForge.Read(bytes, "manifest.json")).RootElement;
        Assert.Equal(1, manifest.GetProperty("format_version").GetInt32());
        Assert.Equal(tenant.ToString("D"), manifest.GetProperty("tenant_id").GetString());
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(BackupArchiveForge.Read(bytes, "data.json"))), manifest.GetProperty("data_sha256").GetString());
        Assert.True(manifest.GetProperty("tables").EnumerateObject().Any());

        // The rules about passwords are data; the passwords and their protected forms never leave the database
        using var data = JsonDocument.Parse(BackupArchiveForge.Read(bytes, "data.json"));
        var columns = data.RootElement.GetProperty("tables").EnumerateObject().SelectMany(t => t.Value.GetProperty("columns").EnumerateArray().Select(c => c.GetString()!)).ToList();
        Assert.DoesNotContain(columns, IsPasswordColumn);
    }

    private static bool IsPasswordColumn(string column) =>
        column.EndsWith("_password", StringComparison.Ordinal) || new[] { "password", "password_hash", "password_protected" }.Contains(column, StringComparer.Ordinal);

    private static async Task<string> CreateBackupAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(Root, new { });
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        var backup = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", backup.GetProperty("status").GetString());
        return backup.Id();
    }

    private static Task<HttpResponseMessage> UploadAsync(HttpClient client, byte[] content, string fileName)
    {
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
        form.Add(file, "file", fileName);
        return client.PostAsync(new Uri($"{Root}/restore-upload", UriKind.Relative), form);
    }

    private static async Task<string?> CodeOfAsync(HttpClient client, byte[] zip)
    {
        using var response = await UploadAsync(client, zip, "backup.zip");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private async Task<string> AddBackupAsync(Guid tenant, string status, DateTime? completedAt = null)
    {
        var backup = new TenantBackup($"{Guid.NewGuid():D}.zip", null);
        backup.AssignTenant(tenant);
        if (string.Equals(status, TenantBackupStatuses.Completed, StringComparison.Ordinal))
        {
            backup.MarkCompleted(10, completedAt ?? DateTime.UtcNow);
        }
        else if (string.Equals(status, TenantBackupStatuses.Failed, StringComparison.Ordinal))
        {
            backup.MarkFailed("disk full");
        }
        else if (string.Equals(status, TenantBackupStatuses.Processing, StringComparison.Ordinal))
        {
            backup.MarkProcessing();
        }

        return await factory.InGlobalScopeAsync(async ctx =>
        {
            _ = ctx.Add(backup);
            _ = await ctx.SaveChangesAsync();
            return backup.Id.ToString("D");
        });
    }

    private async Task<string?> StateAsync(string email)
    {
        using var client = await factory.CreateBearerClientAsync(email);
        using var response = await client.GetAtAsync($"{Root}/status");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("state").GetString();
    }
}
