// <copyright file="ArubaSdiRoutingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Aruba;
using FatturaFacile.IntegrationTests.Ecommerce;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Aruba;

/// <summary>
/// The Aruba channel of the SDI: invoices go to Aruba only for the companies on it, and the registration decorates only
/// the channel gateway.
/// </summary>
public sealed class ArubaSdiRoutingTests
{
    private static readonly Tenant Company = new("Company", "Company SA", "IT", "EUR");

    [Fact]
    public async Task AnInvoice_GoesToArubaOrToTheOtherChannel()
    {
        var inner = new Mock<ISdiGateway>();
        var aruba = new InProcessArubaGateway(new FixedTimeProvider(DateTimeOffset.UnixEpoch));
        var other = new SdiSendResult(SdiChannels.Pec, "pec-1", Error: null);
        _ = inner.SetupSequence(g => g.ChannelFor(Company)).Returns(SdiChannels.Pec).Returns(SdiChannels.Aruba).Returns(SdiChannels.Aruba);
        _ = inner.Setup(g => g.SendAsync(Company, "a.xml", "<a/>", default)).ReturnsAsync(other);
        var gateway = new ArubaSdiGateway(inner.Object, aruba);

        var elsewhere = await gateway.SendAsync(Company, "a.xml", "<a/>", default);
        var uploaded = await gateway.SendAsync(Company, "a.xml", "<a/>", default);
        aruba.Outage = "Aruba is down.";
        var failed = await gateway.SendAsync(Company, "a.xml", "<a/>", default);

        Assert.Same(other, elsewhere);
        Assert.Equal((SdiChannels.Aruba, null), (uploaded.Provider, uploaded.Error));
        Assert.StartsWith("SIM-OUT-", uploaded.Identifier, StringComparison.Ordinal);
        Assert.Equal((null, "Aruba is down."), (failed.Identifier, failed.Error));
    }

    [Fact]
    public async Task WithoutTheChannelGateway_NothingIsDecorated()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();
        var other = Mock.Of<ISdiGateway>();
        _ = services.AddSingleton(TimeProvider.System);

        _ = services.AddArubaInfrastructure(configuration);
        Assert.DoesNotContain(services, d => d.ServiceType == typeof(ISdiGateway));
        _ = services.AddSingleton(other);
        _ = services.AddArubaInfrastructure(configuration);

        await using var provider = services.BuildServiceProvider();
        Assert.Same(other, provider.GetRequiredService<ISdiGateway>());
        Assert.IsType<InProcessArubaGateway>(provider.GetRequiredService<IArubaGateway>());
    }
}
