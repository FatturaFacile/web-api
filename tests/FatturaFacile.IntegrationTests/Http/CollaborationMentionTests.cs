// <copyright file="CollaborationMentionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The e-mail notice of a mention.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CollaborationMentionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collaboration";

    /// <summary>A mention is e-mailed through the simulating default driver and logged; a disabled channel sends nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Mention_IsLoggedInTheDeliveryLog()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabMention");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (comments, colleague) = await PrepareAsync(owner, world);

        using var created = await owner.PostJsonAsync(comments, new { body = "Please check", mentions = new[] { colleague } });
        var sent = await LogsAsync(world.Tenant);
        using var disabled = await owner.PutJsonAsync("/api/v1/communication/channels/email", new { driver = "local", is_enabled = false });
        using var silent = await owner.PostJsonAsync(comments, new { body = "Again", mentions = new[] { colleague } });
        var afterwards = await LogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var log = Assert.Single(sent);
        Assert.Equal(world.ReaderEmail, log.Recipient);
        Assert.Equal("simulated", log.Status);
        Assert.Contains("Mentioned AG", log.Subject, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, disabled.StatusCode);
        Assert.Equal(HttpStatusCode.Created, silent.StatusCode);
        Assert.Single(afterwards);
    }

    /// <summary>A transport that throws never fails the comment.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Mention_FailureDoesNotFailTheComment()
    {
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddScoped<ICommunicationTransport>(_ => new ThrowingTransport())));
        var world = await factory.SeedCatalogWorldAsync("CollabMentionFail");
        using var owner = host.CreateClient();
        owner.BaseAddress = new Uri("https://localhost");
        _ = await owner.AuthorizeAsync(world.OwnerEmail);
        var (comments, colleague) = await PrepareAsync(owner, world);

        using var created = await owner.PostJsonAsync(comments, new { body = "Please check", mentions = new[] { colleague } });
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CollabComments.IgnoreQueryFilters().CountAsync(c => c.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(1, stored);
    }

    private Task<List<DeliveryLog>> LogsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<DeliveryLog>().IgnoreQueryFilters().Where(l => l.TenantId == tenant).ToListAsync());

    private async Task<(string Comments, Guid Colleague)> PrepareAsync(HttpClient owner, CatalogWorld world)
    {
        var contact = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new Contact(ContactTypes.Customer, "CH");
            row.SetLegalProfile(legalType: null, "Mentioned AG", firstName: null, lastName: null);
            row.AssignTenant(world.Tenant);
            _ = ctx.Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        using var mentionable = await owner.GetAtAsync($"{Root}/mentionable-users?q={Uri.EscapeDataString(world.ReaderEmail)}");
        var colleague = (await mentionable.DataAsync()).EnumerateArray().Single().GetProperty("id").GetGuid();
        return ($"{Root}/records/contact/{contact}/comments", colleague);
    }

    private sealed class ThrowingTransport : ICommunicationTransport
    {
        public Task<TransportResult> SendAsync(TransportMessage message, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("No transport.");
    }
}
