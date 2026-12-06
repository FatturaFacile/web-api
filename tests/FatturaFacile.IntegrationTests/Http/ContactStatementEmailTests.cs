// <copyright file="ContactStatementEmailTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Net;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactStatementEmailTests(ContactStatementEmailTests.MailerFactory factory) : IClassFixture<ContactStatementEmailTests.MailerFactory>
{
    [Fact]
    public async Task Email_DefaultsToTheContactAddress()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Mail default", configure: c => c.SetChannels("billing@acme.test", null));

        using var response = await http.PostAsJsonAsync(Path(contact), new { as_of = "2025-01-31" });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(contact.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal("billing@acme.test", data.GetProperty("to").GetString());
        Assert.StartsWith("2025-01-31", data.GetProperty("as_of").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, data.GetProperty("sent_at").ValueKind);
        Assert.Equal(0m, data.GetProperty("total_due").AsDecimal());
        Assert.Contains(factory.Sent, s => string.Equals(s.Recipient, "billing@acme.test", StringComparison.Ordinal) && s.Statement.Contact.Id == contact);
    }

    [Fact]
    public async Task Email_UsesTheExplicitRecipientTrimmed()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Mail explicit", configure: c => c.SetChannels("billing@acme.test", null));
        var noEmail = await factory.AddContactAsync(world.Tenant, "Mail none");

        using var explicitTo = await http.PostAsJsonAsync(Path(contact), new { to = " accounting@acme.test " });
        using var withoutContactEmail = await http.PostAsJsonAsync(Path(noEmail), new { to = "other@acme.test" });

        Assert.Equal(HttpStatusCode.OK, explicitTo.StatusCode);
        Assert.Equal("accounting@acme.test", (await explicitTo.DataAsync()).GetProperty("to").GetString());
        Assert.Equal(HttpStatusCode.OK, withoutContactEmail.StatusCode);
        Assert.Contains(factory.Sent, s => string.Equals(s.Recipient, "other@acme.test", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Email_WithoutAnyRecipient_IsRejectedBeforeSending()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Mail nobody");
        var before = factory.Sent.Count(s => s.Statement.Contact.Id == contact);

        using var response = await http.PostAsJsonAsync(Path(contact), new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("to"));
        Assert.Equal(before, factory.Sent.Count(s => s.Statement.Contact.Id == contact));
    }

    private static string Path(Guid contact) => $"{CrmApiExtensions.Contacts}/{contact}/statement/email";

    private async Task<(HttpClient Client, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("StatementMail");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }

    public sealed class MailerFactory : ApiFactory
    {
        private readonly ConcurrentQueue<(ContactStatementDto Statement, string Recipient)> _sent = new();

        public IReadOnlyCollection<(ContactStatementDto Statement, string Recipient)> Sent => _sent;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            base.ConfigureWebHost(builder);
            _ = builder.ConfigureServices(services => services.AddSingleton<IStatementMailer>(new RecordingMailer(_sent)));
        }
    }

    private sealed class RecordingMailer(ConcurrentQueue<(ContactStatementDto Statement, string Recipient)> sent) : IStatementMailer
    {
        public Task SendAsync(ContactStatementDto statement, string recipient, CancellationToken cancellationToken)
        {
            sent.Enqueue((statement, recipient));
            return Task.CompletedTask;
        }
    }
}
