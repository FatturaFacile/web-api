// <copyright file="SdiEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Sdi;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Sdi;

/// <summary>
/// The file progressive when the configuration is ahead or exhausted, Latin-1 invoices and default locations.
/// </summary>
public sealed class SdiEdgeTests
{
    [Fact]
    public async Task TheProgressive_ContinuesAfterTheConfiguredCounter_UntilNoneIsLeft()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async context => tenant = (await TestData.AddTenantAsync(context)).Id);

        var progressives = await db.InTenantAsync(tenant, async (context, _) =>
        {
            var configuration = new SdiConfiguration();
            configuration.AssignTenant(tenant);
            context.Add(configuration);
            await context.SaveChangesAsync();
            await context.Set<SdiConfiguration>().ExecuteUpdateAsync(set => set.SetProperty(c => c.ProgressivoInvioCounter, 10));
            var sequence = new EfSdiProgressiveSequence(context);
            var first = await sequence.NextAsync(tenant, default);
            var second = await sequence.NextAsync(tenant, default);
            await sequence.LockAsync(tenant, default);
            return new[] { first, second };
        });

        var exhausted = await db.InTenantAsync(tenant, async (context, _) =>
        {
            await context.Set<Tenant>().Where(t => t.Id == tenant).ExecuteUpdateAsync(set => set.SetProperty(t => t.SdiFileCounter, 60_466_175));
            return await Assert.ThrowsAsync<BusinessRuleViolationException>(() => new EfSdiProgressiveSequence(context).NextAsync(tenant, default));
        });

        Assert.Equal([11, 12], progressives);
        Assert.Equal("sdi_progressive_exhausted", exhausted.Code);
    }

    [Fact]
    public void ALatin1Invoice_IsDecodedByItsDeclaration()
    {
        const string xml = """<?xml version="1.0" encoding="ISO-8859-1"?><FatturaElettronica><Nome>Niccolò</Nome></FatturaElettronica>""";

        var opened = new CmsP7mReader().Open(Encoding.Latin1.GetBytes(xml));

        Assert.Equal(xml, opened.Xml);
    }

    [Fact]
    public async Task TheFileStore_HasADefaultDirectory()
    {
        var store = new FileSystemSdiFileStore(Options.Create(new SdiStorageOptions()));

        Assert.Null(await store.ReadAsync("missing/" + Guid.NewGuid().ToString("N") + ".xml", default));
    }

    [Fact]
    public async Task AChannelWithoutHandshake_SwitchesStreams()
    {
        await using var plain = new ScriptedStream();
        await using var secured = new ScriptedStream();
        var channel = new PecChannel(plain, secured);

        await channel.UpgradeAsync(default);

        Assert.False(channel.NeedsUpgrade);
        Assert.Same(secured, channel.Stream);
    }
}
