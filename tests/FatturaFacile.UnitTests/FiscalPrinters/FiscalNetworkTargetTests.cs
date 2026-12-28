// <copyright file="FiscalNetworkTargetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;

namespace FatturaFacile.UnitTests.FiscalPrinters;

/// <summary>Which printer targets the server may reach.</summary>
public sealed class FiscalNetworkTargetTests
{
    /// <summary>LAN addresses are allowed; the server itself, link-local and metadata endpoints are not.</summary>
    /// <param name="address">The address.</param>
    /// <param name="allowed">The expected verdict.</param>
    [Theory]
    [InlineData("192.168.1.50", true)]
    [InlineData("10.0.0.9", true)]
    [InlineData("172.16.4.4", true)]
    [InlineData("fd12::1", true)]
    [InlineData("127.0.0.1", false)]
    [InlineData("127.8.8.8", false)]
    [InlineData("0.0.0.0", false)]
    [InlineData("169.254.169.254", false)]
    [InlineData("100.100.100.200", false)]
    [InlineData("168.63.129.16", false)]
    [InlineData("224.0.0.1", false)]
    [InlineData("255.255.255.255", false)]
    [InlineData("::1", false)]
    [InlineData("::", false)]
    [InlineData("fe80::1", false)]
    [InlineData("fd00:ec2::254", false)]
    [InlineData("::ffff:127.0.0.1", false)]
    [InlineData("64:ff9b::a9fe:a9fe", false)]
    public void IsAllowed_BlocksSpecialRanges(string address, bool allowed) =>
        Assert.Equal(allowed, FiscalNetworkTarget.IsAllowed(IPAddress.Parse(address)));

    /// <summary>Host names that denote the server or the metadata service, and anything that is not a bare host, are refused.</summary>
    /// <param name="host">The host.</param>
    /// <param name="allowed">The expected verdict.</param>
    [Theory]
    [InlineData("printer.lan", true)]
    [InlineData("localhost", false)]
    [InlineData("LOCALHOST.", false)]
    [InlineData("a.localhost", false)]
    [InlineData("metadata.google.internal", false)]
    [InlineData("2130706433", false)]
    [InlineData("host/path", false)]
    [InlineData("user@host", false)]
    [InlineData("host:80", false)]
    public void IsAllowedHost_RefusesUnsafeNames(string host, bool allowed) => Assert.Equal(allowed, FiscalNetworkTarget.IsAllowedHost(host));

    /// <summary>Serial and USB ports belong to the local bridge.</summary>
    [Fact]
    public void IsLocalPort_RecognisesBridgePorts()
    {
        Assert.True(FiscalNetworkTarget.IsLocalPort("COM3"));
        Assert.True(FiscalNetworkTarget.IsLocalPort("/dev/ttyUSB0"));
        Assert.False(FiscalNetworkTarget.IsLocalPort("192.168.1.2"));
        Assert.False(FiscalNetworkTarget.IsLocalPort(address: null));
    }

    /// <summary>The connection refuses a loopback target before anything is sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Connection_RefusesLoopback_WithoutReachingIt()
    {
        var connection = new NetworkFiscalDeviceConnection();
        var endpoint = new FiscalDeviceEndpoint("CustomProtocol", "127.0.0.1", 9100, 500, new Dictionary<string, string>(StringComparer.Ordinal));

        var error = await Assert.ThrowsAsync<FiscalDeviceUnreachableException>(() => connection.ExchangeAsync(endpoint, "receipt", "<x/>", CancellationToken.None));

        Assert.False(error.MayHaveReached);
    }
}
