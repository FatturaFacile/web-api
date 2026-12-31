// <copyright file="AssociationsProtocolAndReceiptsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the protocol register and the staff receipts (T2-22).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsProtocolAndReceiptsTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Protocol = "/api/v1/associations/protocol";

    private const string Receipts = "/api/v1/associations/receipts";

    /// <summary>Every route needs a user; only who manages the association registers; unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedAssociationAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var id = Guid.NewGuid();
        foreach (var route in new[] { Protocol, $"{Protocol}/{id}/download", Receipts, $"{Receipts}/{id}/pdf" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        }

        using var forbidden = await reader.PostAsJsonAsync($"{Protocol}/{id}/cancel", new { reason = "Wrong" });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        foreach (var route in new[] { $"{Protocol}/{id}/download", $"{Receipts}/{id}/pdf" })
        {
            using var missing = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var cancel = await owner.PostAsJsonAsync($"{Protocol}/{id}/cancel", new { reason = "Wrong" });
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
    }

    /// <summary>Registrations are numbered per year, keep their document and are cancelled once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Protocol_NumbersDownloadsAndCancels()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var year = DateTime.UtcNow.Year;

        using var sideways = Form("sideways", "Permit");
        using var invalid = await owner.PostAsync(Protocol, sideways);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var linked = Form("incoming", "Permit");
        using var meetingId = new StringContent(Guid.NewGuid().ToString());
        linked.Add(meetingId, "meeting_id");
        using var unknownMeeting = await owner.PostAsync(Protocol, linked);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownMeeting.StatusCode);
        using var executable = WithFile(Form("incoming", "Permit"), "tool.exe");
        using var refused = await owner.PostAsync(Protocol, executable);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);

        using var withFile = WithFile(Form("incoming", "Permit"), "letter.txt");
        using var first = await owner.PostAsync(Protocol, withFile);
        var entry = await first.DataAsync(HttpStatusCode.Created);
        Assert.Equal(string.Create(CultureInfo.InvariantCulture, $"PROT{year}-00001"), entry.GetProperty("number").GetString());
        Assert.Equal("Town hall", entry.GetProperty("correspondent").GetString());
        using var plain = Form("outgoing", "Answer");
        using var second = await owner.PostAsync(Protocol, plain);
        var other = await second.DataAsync(HttpStatusCode.Created);
        Assert.Equal(string.Create(CultureInfo.InvariantCulture, $"PROT{year}-00002"), other.GetProperty("number").GetString());

        using var list = await owner.GetAsync(string.Create(CultureInfo.InvariantCulture, $"{Protocol}?year={year}"));
        var rows = await list.DataAsync();
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(other.GetProperty("id").GetString(), rows[0].GetProperty("id").GetString());
        using var earlier = await owner.GetAsync(string.Create(CultureInfo.InvariantCulture, $"{Protocol}?year={year - 1}"));
        Assert.Equal(0, (await earlier.DataAsync()).GetArrayLength());

        var path = $"{Protocol}/{entry.GetProperty("id").GetString()}";
        using var download = await owner.GetAsync($"{path}/download");
        Assert.Equal("protocol", Encoding.UTF8.GetString(await download.Content.ReadAsByteArrayAsync()));
        using var noFile = await owner.GetAsync($"{Protocol}/{other.GetProperty("id").GetString()}/download");
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);

        using var noReason = await owner.PostAsJsonAsync($"{path}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var cancelled = await owner.PostAsJsonAsync($"{path}/cancel", new { reason = "Registered twice" });
        Assert.NotEqual(JsonValueKind.Null, (await cancelled.DataAsync()).GetProperty("cancelled_at").ValueKind);
        using var again = await owner.PostAsJsonAsync($"{path}/cancel", new { reason = "Again" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    /// <summary>The staff list the receipts and print them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Receipts_AreListedAndPrinted()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var year = DateTime.UtcNow.Year;
        Guid receiptId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
            var receipt = new AssociationReceipt
            {
                Number = "R-1",
                FiscalYear = year,
                SequentialNumber = 1,
                Kind = "full",
                MemberId = seed.AdultId,
                IssuedOn = DateOnly.FromDateTime(DateTime.UtcNow),
                Amount = 50m,
                Description = "Annual fee",
                HolderProtected = protector.Protect(JsonSerializer.Serialize(new ReceiptHolder("Giulia Bianchi", "Anna Bianchi", "TAX", "1990-05-10", "giulia@example.com", "Via Roma 1"))),
                CancelledAt = DateTime.UtcNow,
            };
            receipt.AssignTenant(seed.World.Tenant);
            _ = db.Add(receipt);
            _ = await db.SaveChangesAsync();
            receiptId = receipt.Id;
        }

        using var list = await owner.GetAsync(string.Create(CultureInfo.InvariantCulture, $"{Receipts}?member_id={seed.AdultId}&fiscal_year={year}"));
        var rows = await list.DataAsync();
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal("R-1", rows[0].GetProperty("number").GetString());
        Assert.False(rows[0].TryGetProperty("holder_protected", out _));
        using var none = await owner.GetAsync(string.Create(CultureInfo.InvariantCulture, $"{Receipts}?fiscal_year={year - 1}"));
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());

        using var pdf = await owner.GetAsync($"{Receipts}/{receiptId}/pdf");
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
    }

    private static MultipartFormDataContent Form(string direction, string subject) => new()
    {
        { new StringContent(direction), "direction" },
        { new StringContent("Town hall"), "correspondent" },
        { new StringContent(subject), "subject" },
    };

    private static MultipartFormDataContent WithFile(MultipartFormDataContent form, string fileName)
    {
        form.Add(new ByteArrayContent("protocol"u8.ToArray()), "file", fileName);
        return form;
    }
}
