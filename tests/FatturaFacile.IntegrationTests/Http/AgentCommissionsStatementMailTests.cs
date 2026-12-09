// <copyright file="AgentCommissionsStatementMailTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsStatementMailTests(StatementMailFactory factory) : IClassFixture<StatementMailFactory>
{
    private const string Statements = AgentCommissionsTestSupport.Root + "/statements";

    [Fact]
    public async Task TheStatement_IsEmailedToTheAgentWithItsPdfAndTheDispatchIsRecorded()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("MailSend");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = (await owner.CreateAgentAsync(world.Anna)).Id();
        await factory.SetEmailAsync(world.Anna, "anna@agents.test");
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "INV-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        var statement = (await owner.GenerateStatementAsync(agent)).Id();

        using var response = await owner.PostAsJsonAsync($"{Statements}/{statement}/send", new { locale = "en" });
        using var again = await owner.PostAsJsonAsync($"{Statements}/{statement}/send", new { recipient = "studio@agents.test", locale = "de" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, data.GetProperty("sent_count").GetInt32());
        Assert.Equal("anna@agents.test", data.GetProperty("sent_to").GetString());
        Assert.NotNull(data.GetProperty("sent_at").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(2, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("sent_count").GetInt32());
        var mails = factory.Mailer.Sent.Where(m => string.Equals(m.AttachmentName, "statement-EC-2026-00001.pdf", StringComparison.Ordinal)).ToList();
        Assert.Equal(2, mails.Count);
        var english = mails.Single(m => string.Equals(m.Recipient, "anna@agents.test", StringComparison.Ordinal));
        Assert.Equal("Commission statement EC-2026-00001", english.Subject);
        Assert.Contains("Net payable: 1'027.56 CHF", english.Body, StringComparison.Ordinal);
        Assert.StartsWith("%PDF-1.4", Encoding.Latin1.GetString(english.Attachment.Span), StringComparison.Ordinal);
        var german = mails.Single(m => string.Equals(m.Recipient, "studio@agents.test", StringComparison.Ordinal));
        Assert.Equal("Provisionsabrechnung EC-2026-00001", german.Subject);
    }
}
