// <copyright file="InventorySafetySheetDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventorySafetySheetDeliveryTests(InventorySafetySheetDeliveryTests.MailFactory factory) : IClassFixture<InventorySafetySheetDeliveryTests.MailFactory>
{
    private const string Root = InventoryTestSupport.Root + "/safety-sheets/deliveries";

    [Fact]
    public async Task Send_MailsTheCurrentSheetInTheLanguageOfTheCustomer_AndRecordsIt()
    {
        var world = await factory.SeedInventoryWorldAsync("SdsSend");
        var product = await factory.AddProductAsync(world.Tenant, "SDS-SEND");
        var customer = await factory.AddContactAsync(world.Tenant, "Sds Buyer SA", configure: c =>
        {
            c.SetChannels("sds-buyer@example.test", null);
            c.SetDocumentLanguage("it");
        });
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-SDS-1", product, product);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await PublishAsync(owner, product, "de", "sds-de.pdf");
        var italian = await PublishAsync(owner, product, "it", "sds-it.pdf");
        factory.Mailer.Reset();

        using var sent = await owner.PostAsync($"{Root}/{note}/send", content: null);
        using var again = await owner.PostAsync($"{Root}/{note}/send", content: null);
        using var listed = await owner.GetAtAsync($"{Root}/{note}");

        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        var result = await sent.DataAsync();
        Assert.Equal((1, "sent"), (result.GetProperty("sent").GetInt32(), result.GetProperty("status").GetString()));
        var message = Assert.Single(factory.Mailer.Messages);
        Assert.Equal(("DDT-SDS-1", "sds-buyer@example.test"), (message.DeliveryNote, message.Recipient));
        Assert.Equal(["sds-it.pdf"], message.Files);
        var nothing = await again.DataAsync();
        Assert.Equal((0, "nothing_to_send"), (nothing.GetProperty("sent").GetInt32(), nothing.GetProperty("status").GetString()));
        var record = Assert.Single((await listed.DataAsync()).EnumerateArray());
        Assert.Equal((note.ToString(), customer.ToString(), "sds-buyer@example.test", "sent", italian.ToString()), (record.GetProperty("delivery_note_id").GetString(), record.GetProperty("contact_id").GetString(), record.GetProperty("email").GetString(), record.GetProperty("status").GetString(), record.GetProperty("version").GetProperty("id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, record.GetProperty("sent_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, record.GetProperty("error").ValueKind);
    }

    [Fact]
    public async Task Send_PicksTheFirstLanguage_WhenTheCustomerSpeaksNoneOfThem_AndSendsNewRevisionsAgain()
    {
        var world = await factory.SeedInventoryWorldAsync("SdsRevision");
        var product = await factory.AddProductAsync(world.Tenant, "SDS-REV");
        var customer = await factory.AddContactAsync(world.Tenant, "Rev Buyer SA", configure: c => c.SetChannels("rev@example.test", null));
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-SDS-2", product);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sheet = await owner.CreateSheetAsync(product, "fr", "Fiche");
        _ = await owner.CreateSheetAsync(product, "it", "Scheda");
        await UploadAsync(owner, sheet, "sds-fr-1.pdf");
        factory.Mailer.Reset();

        using var first = await owner.PostAsync($"{Root}/{note}/send", content: null);
        await UploadAsync(owner, sheet, "sds-fr-2.pdf");
        using var second = await owner.PostAsync($"{Root}/{note}/send", content: null);
        using var listed = await owner.GetAtAsync($"{Root}/{note}");

        Assert.Equal("sent", (await first.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("sent", (await second.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(["sds-fr-1.pdf", "sds-fr-2.pdf"], factory.Mailer.Messages.SelectMany(m => m.Files));
        Assert.Equal(2, (await listed.DataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task Send_WithoutAnEmailAddress_IsSkipped_AndWithAFailingMailIsRecordedAsFailed_ThenRetried()
    {
        var world = await factory.SeedInventoryWorldAsync("SdsFail");
        var product = await factory.AddProductAsync(world.Tenant, "SDS-FAIL");
        var silent = await factory.AddContactAsync(world.Tenant, "Silent SA");
        var reachable = await factory.AddContactAsync(world.Tenant, "Reachable SA", configure: c => c.SetChannels("reach@example.test", null));
        var silentNote = await factory.AddDeliveryNoteAsync(world.Tenant, silent, "DDT-SDS-3", product);
        var failingNote = await factory.AddDeliveryNoteAsync(world.Tenant, reachable, "DDT-SDS-4", product);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await PublishAsync(owner, product, "en", "sds.pdf");
        factory.Mailer.Reset();

        using var skipped = await owner.PostAsync($"{Root}/{silentNote}/send", content: null);
        factory.Mailer.FailWith = "SMTP is down";
        using var failed = await owner.PostAsync($"{Root}/{failingNote}/send", content: null);
        factory.Mailer.FailWith = null;
        using var retried = await owner.PostAsync($"{Root}/{failingNote}/send", content: null);

        var skippedResult = await skipped.DataAsync();
        Assert.Equal((0, "skipped"), (skippedResult.GetProperty("sent").GetInt32(), skippedResult.GetProperty("status").GetString()));
        Assert.Equal((0, "failed"), ((await failed.DataAsync()).GetProperty("sent").GetInt32(), (await failed.DataAsync()).GetProperty("status").GetString()));
        Assert.Equal((1, "sent"), ((await retried.DataAsync()).GetProperty("sent").GetInt32(), (await retried.DataAsync()).GetProperty("status").GetString()));
        var (skippedStatus, skippedEmail, skippedError) = Assert.Single(await factory.SheetDeliveriesAsync(silentNote));
        Assert.Equal(("skipped", null, "The customer has no email address."), (skippedStatus, skippedEmail, skippedError));
        var (retriedStatus, retriedEmail, retriedError) = Assert.Single(await factory.SheetDeliveriesAsync(failingNote));
        Assert.Equal(("sent", "reach@example.test", null), (retriedStatus, retriedEmail, retriedError));
        Assert.Single(factory.Mailer.Messages);
    }

    [Fact]
    public async Task Send_RecordsTheMessageOfAFailingTransport()
    {
        var world = await factory.SeedInventoryWorldAsync("SdsUnavailable");
        var product = await factory.AddProductAsync(world.Tenant, "SDS-UNAV");
        var customer = await factory.AddContactAsync(world.Tenant, "Unavailable SA", configure: c => c.SetChannels("unavailable@example.test", null));
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-SDS-5", product);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await PublishAsync(owner, product, "en", "sds.pdf");
        factory.Mailer.FailWith = "No mail transport is configured to send safety data sheets.";

        using var response = await owner.PostAsync($"{Root}/{note}/send", content: null);
        factory.Mailer.FailWith = null;

        Assert.Equal("failed", (await response.DataAsync()).GetProperty("status").GetString());
        var (status, _, error) = Assert.Single(await factory.SheetDeliveriesAsync(note));
        Assert.Equal(("failed", "No mail transport is configured to send safety data sheets."), (status, error));
    }

    [Fact]
    public async Task Send_ValidatesTheDeliveryNote_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("SdsAccess");
        var customer = await factory.AddContactAsync(world.Tenant, "Access SA");
        var empty = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-SDS-6");
        var foreign = await factory.SeedInventoryWorldAsync("SdsForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var nothing = await owner.PostAsync($"{Root}/{empty}/send", content: null);
        using var unknown = await owner.PostAsync($"{Root}/{Guid.NewGuid()}/send", content: null);
        using var readOnly = await reader.PostAsync($"{Root}/{empty}/send", content: null);
        using var noModule = await denied.PostAsync($"{Root}/{empty}/send", content: null);
        using var hidden = await stranger.PostAsync($"{Root}/{empty}/send", content: null);
        using var listedByReader = await reader.GetAtAsync($"{Root}/{empty}");
        using var listedByDenied = await denied.GetAtAsync($"{Root}/{empty}");
        using var listedByStranger = await stranger.GetAtAsync($"{Root}/{empty}");

        Assert.Equal("nothing_to_send", (await nothing.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, (await listedByReader.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, listedByDenied.StatusCode);
        Assert.Equal(0, (await listedByStranger.DataAsync()).GetArrayLength());
    }

    private static async Task<Guid> PublishAsync(HttpClient client, Guid product, string language, string fileName)
    {
        var sheet = await client.CreateSheetAsync(product, language, "Sheet " + language);
        return await UploadAsync(client, sheet, fileName);
    }

    private static async Task<Guid> UploadAsync(HttpClient client, Guid sheet, string fileName)
    {
        using var response = await client.UploadVersionAsync(sheet, [("revision_date", "2026-01-01"), ("hazard_classes[]", "flammable")], InventorySafetySheetSupport.PdfBytes, fileName);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.DataAsync()).GetProperty("id").GetString()!);
    }

    public sealed class MailFactory : ApiFactory
    {
        public RecordingMailer Mailer { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            base.ConfigureWebHost(builder);
            _ = builder.ConfigureTestServices(services => services.AddSingleton<ISafetySheetMailer>(Mailer));
        }
    }

    public sealed record SentMessage(string DeliveryNote, string Recipient, IReadOnlyList<string> Files);

    public sealed class RecordingMailer : ISafetySheetMailer
    {
        private readonly List<SentMessage> _messages = [];

        public IReadOnlyList<SentMessage> Messages => _messages;

        public string? FailWith { get; set; }

        public void Reset() => _messages.Clear();

        public Task SendAsync(string deliveryNoteNumber, string recipient, IReadOnlyList<SafetySheetFile> sheets, CancellationToken cancellationToken)
        {
            if (FailWith is { } reason)
            {
                return Task.FromException(new ServiceUnavailableException("safety_sheet_mail_unavailable", reason));
            }

            _messages.Add(new SentMessage(deliveryNoteNumber, recipient, [.. sheets.Select(s => s.FileName)]));
            return Task.CompletedTask;
        }
    }
}
