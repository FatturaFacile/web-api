// <copyright file="ArubaSdiGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Aruba;
using FatturaFacile.Infrastructure.Sdi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The SDI channel of the tenants that send through Aruba, and how it is registered.</summary>
public sealed class ArubaSdiGatewayTests
{
    private readonly Mock<ISdiGateway> _inner = new();
    private readonly Mock<IArubaGateway> _aruba = new();
    private readonly Tenant _tenant = new("Acme", "Acme SA");

    /// <summary>A tenant of the Aruba channel sends through Aruba, and the identifier of Aruba is the identifier of the transmission.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_UploadsTheFileForTheArubaChannel()
    {
        _inner.Setup(g => g.ChannelFor(_tenant)).Returns(SdiChannels.Aruba);
        ArubaUploadRequest? uploaded = null;
        _aruba.Setup(g => g.UploadInvoiceAsync(It.IsAny<ArubaUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<ArubaUploadRequest, CancellationToken>((request, _) => uploaded = request)
            .ReturnsAsync(new ArubaUploadReceipt("A1", "f.xml"));
        var gateway = new ArubaSdiGateway(_inner.Object, _aruba.Object);

        var result = await gateway.SendAsync(_tenant, "f.xml", "<x/>", CancellationToken.None);

        Assert.True(result.Accepted);
        Assert.Equal("A1", result.Identifier);
        Assert.Equal(SdiChannels.Aruba, result.Provider);
        Assert.Equal("f.xml", uploaded!.Filename);
        Assert.Equal("<x/>", Encoding.UTF8.GetString(uploaded.Content.Span));
        _inner.Verify(g => g.SendAsync(It.IsAny<Tenant>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>A refusal of Aruba is a result of the channel, not an exception.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_ReportsAnArubaFailureAsARefusal()
    {
        _inner.Setup(g => g.ChannelFor(_tenant)).Returns(SdiChannels.Aruba);
        _aruba.Setup(g => g.UploadInvoiceAsync(It.IsAny<ArubaUploadRequest>(), It.IsAny<CancellationToken>())).ThrowsAsync(new UpstreamFailureException("aruba_unavailable", "Aruba is down."));
        var gateway = new ArubaSdiGateway(_inner.Object, _aruba.Object);

        var result = await gateway.SendAsync(_tenant, "f.xml", "<x/>", CancellationToken.None);

        Assert.False(result.Accepted);
        Assert.Equal("Aruba is down.", result.Error);
    }

    /// <summary>Every other channel is left to the gateway that is decorated, which also tells the channel.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_LeavesTheOtherChannelsToTheInnerGateway()
    {
        var expected = new SdiSendResult(SdiChannels.Manual, "f", Error: null);
        _inner.Setup(g => g.ChannelFor(_tenant)).Returns(SdiChannels.Manual);
        _inner.Setup(g => g.SendAsync(_tenant, "f.xml", "<x/>", It.IsAny<CancellationToken>())).ReturnsAsync(expected);
        var gateway = new ArubaSdiGateway(_inner.Object, _aruba.Object);

        Assert.Same(expected, await gateway.SendAsync(_tenant, "f.xml", "<x/>", CancellationToken.None));
        Assert.Equal(SdiChannels.Manual, gateway.ChannelFor(_tenant));
        await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.SendAsync(null!, "f.xml", "<x/>", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.SendAsync(_tenant, null!, "<x/>", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.SendAsync(_tenant, "f.xml", null!, CancellationToken.None));
    }

    /// <summary>The registration decorates the default SDI gateway, leaves a gateway of the host alone and exposes the simulator hooks.</summary>
    [Fact]
    public void Registration_DecoratesOnlyTheDefaultGateway()
    {
        var configuration = new ConfigurationBuilder().Build();
        var standard = new ServiceCollection();
        _ = standard.AddSingleton(TimeProvider.System);
        _ = standard.AddOptions<SdiOptions>();
        _ = standard.AddScoped<ISdiGateway, ChannelSdiGateway>();
        _ = standard.AddArubaInfrastructure(configuration);
        var custom = new ServiceCollection();
        _ = custom.AddSingleton(TimeProvider.System);
        _ = custom.AddScoped<ISdiGateway>(_ => _inner.Object);
        _ = custom.AddArubaInfrastructure(configuration);

        using var standardProvider = standard.BuildServiceProvider();
        using var customProvider = custom.BuildServiceProvider();
        using var standardScope = standardProvider.CreateScope();
        using var customScope = customProvider.CreateScope();

        Assert.IsType<ArubaSdiGateway>(standardScope.ServiceProvider.GetRequiredService<ISdiGateway>());
        Assert.Same(_inner.Object, customScope.ServiceProvider.GetRequiredService<ISdiGateway>());
        Assert.Same(standardProvider.GetRequiredService<IArubaGateway>(), standardProvider.GetRequiredService<IArubaSimulator>());
    }
}
