// <copyright file="DebtCollectionNoticesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DunningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The notices, their delivery receipts and the dispatch batches of the dunning module.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionNoticesTests(DunningFactory factory) : IClassFixture<DunningFactory>
{
    [Fact]
    public async Task Notices_AreListedShownRenderedAndExported()
    {
        var (world, client, customer) = await SeedAsync("DcNotices", "avviso@example.test");
        var notice = await GenerateAsync(client, world.Tenant, customer);
        var id = notice.GetProperty("id").GetGuid();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var index = await reader.GetAtAsync($"{Root}/notices?customer_id={customer}&status=draft&kind=reminder");
        using var empty = await reader.GetAtAsync($"{Root}/notices?status=cancelled");
        using var show = await reader.GetAtAsync($"{Root}/notices/{id}");
        using var pdf = await reader.GetAtAsync($"{Root}/notices/{id}/pdf");
        using var export = await reader.GetAtAsync($"{Root}/notices/{id}/export");
        using var missing = await reader.GetAtAsync($"{Root}/notices/{Guid.NewGuid()}");
        using var missingPdf = await reader.GetAtAsync($"{Root}/notices/{Guid.NewGuid()}/pdf");
        using var missingExport = await reader.GetAtAsync($"{Root}/notices/{Guid.NewGuid()}/export");
        using var invalid = await reader.GetAtAsync($"{Root}/notices?status=lost&kind=x&level=9&customer_id=nope&batch_id=nope");
        using var denied = await member.GetAtAsync($"{Root}/notices");

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Single((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var shown = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, shown.GetProperty("id").GetGuid());
        Assert.Equal(1, shown.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        var pdfBytes = await pdf.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdfBytes, 0, 4));
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        await using var zip = new ZipArchive(new MemoryStream(await export.Content.ReadAsByteArrayAsync()));
        Assert.NotEmpty(zip.Entries);
        Assert.Contains(zip.Entries, e => e.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPdf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingExport.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Send_DeliversTheNotice_OrMarksItFailed_AndRefusesASecondSend()
    {
        var (world, client, customer) = await SeedAsync("DcSend", "consegna@example.test");
        var failing = await factory.AddContactAsync(world.Tenant, "Cliente Casella Piena", country: "IT", configure: c => c.SetChannels("fail@example.test", null));
        var noAddress = await factory.AddContactAsync(world.Tenant, "Cliente Senza Indirizzo", country: "IT");
        var good = await GenerateAsync(client, world.Tenant, customer);
        var bad = await GenerateAsync(client, world.Tenant, failing);
        var nobody = await GenerateAsync(client, world.Tenant, noAddress);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var sent = await client.PostAsJsonAsync($"{Root}/notices/{good.GetProperty("id").GetGuid()}/send", new { channel = "email" });
        using var again = await client.PostAsJsonAsync($"{Root}/notices/{good.GetProperty("id").GetGuid()}/send", new { channel = "email" });
        using var failed = await client.PostAsync($"{Root}/notices/{bad.GetProperty("id").GetGuid()}/send", content: null);
        using var unaddressed = await client.PostAsJsonAsync($"{Root}/notices/{nobody.GetProperty("id").GetGuid()}/send", new { channel = "sms" });
        using var wrongChannel = await client.PostAsJsonAsync($"{Root}/notices/{bad.GetProperty("id").GetGuid()}/send", new { channel = "telepathy" });
        using var missing = await client.PostAsync($"{Root}/notices/{Guid.NewGuid()}/send", content: null);
        using var forbidden = await reader.PostAsync($"{Root}/notices/{bad.GetProperty("id").GetGuid()}/send", content: null);

        var delivered = (await sent.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal("sent", delivered.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var rejected = (await failed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("failed", rejected.GetProperty("status").GetString());
        Assert.Equal("failed", (await (await client.GetAtAsync($"{Root}/notices/{nobody.GetProperty("id").GetGuid()}")).ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongChannel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.NotEqual(HttpStatusCode.InternalServerError, unaddressed.StatusCode);
    }

    [Fact]
    public async Task Cancel_RewindsADraftNotice_ButNotASentOne()
    {
        var (world, client, customer) = await SeedAsync("DcCancel", "annulla@example.test");
        var draft = await GenerateAsync(client, world.Tenant, customer, postCharges: true);
        var other = await factory.AddContactAsync(world.Tenant, "Cliente Altro", country: "IT", configure: c => c.SetChannels("altro@example.test", null));
        var sentNotice = await GenerateAsync(client, world.Tenant, other);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await client.PostAsync($"{Root}/notices/{sentNotice.GetProperty("id").GetGuid()}/send", content: null);

        using var forbidden = await reader.PostAsync($"{Root}/notices/{draft.GetProperty("id").GetGuid()}/cancel", content: null);
        using var cancelled = await client.PostAsync($"{Root}/notices/{draft.GetProperty("id").GetGuid()}/cancel", content: null);
        using var tooLate = await client.PostAsync($"{Root}/notices/{sentNotice.GetProperty("id").GetGuid()}/cancel", content: null);
        using var twice = await client.PostAsync($"{Root}/notices/{draft.GetProperty("id").GetGuid()}/cancel", content: null);
        using var missing = await client.PostAsync($"{Root}/notices/{Guid.NewGuid()}/cancel", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task PecReceipts_AreRecordedOnce_AndOnlyForSentPecNotices()
    {
        var (world, client, customer) = await SeedAsync("DcReceipts", "ricevute@example.test");
        var pec = await factory.AddContactAsync(world.Tenant, "Cliente Pec", country: "IT", configure: c => c.SetInvoicing(null, "cliente@pec.example.test", null));
        var draft = await GenerateAsync(client, world.Tenant, pec, channel: "pec");
        var id = draft.GetProperty("id").GetGuid();
        var mail = await GenerateAsync(client, world.Tenant, customer);
        _ = await client.PostAsync($"{Root}/notices/{mail.GetProperty("id").GetGuid()}/send", content: null);
        using var tooEarly = await client.PostAsJsonAsync($"{Root}/notices/{id}/pec-receipts", new { kind = "consegna", message_id = "<m1@pec.test>" });
        using var sent = await client.PostAsJsonAsync($"{Root}/notices/{id}/send", new { channel = "pec" });

        using var accepted = await client.PostAsJsonAsync($"{Root}/notices/{id}/pec-receipts", new { kind = "accettazione", message_id = "<m2@pec.test>", received_at = "2025-02-06", notes = "ok" });
        using var delivered = await client.PostAsJsonAsync($"{Root}/notices/{id}/pec-receipts", new { kind = "consegna", message_id = "<m3@pec.test>" });
        using var duplicate = await client.PostAsJsonAsync($"{Root}/notices/{id}/pec-receipts", new { kind = "consegna", message_id = "<m3@pec.test>" });
        using var notPec = await client.PostAsJsonAsync($"{Root}/notices/{mail.GetProperty("id").GetGuid()}/pec-receipts", new { kind = "consegna", message_id = "<m4@pec.test>" });
        using var invalid = await client.PostAsJsonAsync($"{Root}/notices/{id}/pec-receipts", new { kind = "boh" });
        using var missing = await client.PostAsJsonAsync($"{Root}/notices/{Guid.NewGuid()}/pec-receipts", new { kind = "consegna", message_id = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.Equal(HttpStatusCode.Created, delivered.StatusCode);
        Assert.Equal(HttpStatusCode.Created, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notPec.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("kind");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var shown = (await (await client.GetAtAsync($"{Root}/notices/{id}")).ReadJsonAsync()).GetProperty("data");
        Assert.Equal("delivered", shown.GetProperty("status").GetString());
        Assert.Equal(2, shown.GetProperty("receipts").GetArrayLength());
    }

    [Fact]
    public async Task Batches_DispatchTheNotices_AndRetryTheFailedOnes()
    {
        var (world, client, customer) = await SeedAsync("DcBatches", "lotto@example.test");
        var failing = await factory.AddContactAsync(world.Tenant, "Cliente Lotto Fallito", country: "IT", configure: c => c.SetChannels("fail@example.test", null));
        var ok = await GenerateAsync(client, world.Tenant, customer);
        var ko = await GenerateAsync(client, world.Tenant, failing);
        var ids = new[] { ok.GetProperty("id").GetGuid(), ko.GetProperty("id").GetGuid() };
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await client.PostAsJsonAsync($"{Root}/batches", new { notice_ids = ids, channel = "email" });
        var batch = (await created.ReadJsonAsync()).GetProperty("data");
        var batchId = batch.GetProperty("id").GetGuid();
        using var show = await reader.GetAtAsync($"{Root}/batches/{batchId}");
        using var index = await reader.GetAtAsync($"{Root}/batches");
        using var retry = await client.PostAsync($"{Root}/batches/{batchId}/retry", content: null);
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/batches", new { notice_ids = ids });
        using var denied = await member.GetAtAsync($"{Root}/batches");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("partial", batch.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(2, (await show.ReadJsonAsync()).GetProperty("data").GetProperty("notices").GetArrayLength());
        Assert.NotEmpty((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Batches_RejectInvalidRequests_AndUnknownRecords()
    {
        var (world, client, customer) = await SeedAsync("DcBatchesInvalid", "lotto2@example.test");
        var notice = await GenerateAsync(client, world.Tenant, customer);
        var id = notice.GetProperty("id").GetGuid();
        _ = await client.PostAsync($"{Root}/notices/{id}/send", content: null);

        using var empty = await client.PostAsJsonAsync($"{Root}/batches", new { notice_ids = Array.Empty<Guid>(), channel = "pigeon" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/batches", new { notice_ids = new[] { Guid.NewGuid() } });
        using var alreadySent = await client.PostAsJsonAsync($"{Root}/batches", new { notice_ids = new[] { id } });
        using var showMissing = await client.GetAtAsync($"{Root}/batches/{Guid.NewGuid()}");
        using var retryMissing = await client.PostAsync($"{Root}/batches/{Guid.NewGuid()}/retry", content: null);
        using var invalidList = await client.GetAtAsync($"{Root}/batches?status=lost");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("notice_ids", "channel");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, alreadySent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, showMissing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, retryMissing.StatusCode);
        Assert.NotEqual(HttpStatusCode.InternalServerError, invalidList.StatusCode);
        Assert.NotNull(world);
    }

    private async Task<(PurchasesWorld World, HttpClient Client, Guid Customer)> SeedAsync(string label, string email)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente " + label, country: "IT", configure: c => c.SetChannels(email, null));
        return (world, client, customer);
    }

    private async Task<JsonElement> GenerateAsync(HttpClient client, Guid tenant, Guid customer, string channel = "email", bool postCharges = false)
    {
        var item = await factory.AddOverdueItemAsync(tenant, customer);
        var proposal = (await (await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}")).ReadJsonAsync()).GetProperty("data");
        using var response = await client.PostAsJsonAsync($"{Root}/proposals/generate", GenerationBody(proposal, ("channel", channel), ("post_charges", postCharges)));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotEqual(Guid.Empty, item);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("notices").EnumerateArray().First().Clone();
    }
}
