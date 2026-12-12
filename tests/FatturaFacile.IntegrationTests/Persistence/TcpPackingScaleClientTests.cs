// <copyright file="TcpPackingScaleClientTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using FatturaFacile.Infrastructure.Wms;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class TcpPackingScaleClientTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

    [Theory]
    [InlineData("127.0.0.1", false)]
    [InlineData("::1", false)]
    [InlineData("0.0.0.0", false)]
    [InlineData("::", false)]
    [InlineData("::ffff:127.0.0.1", false)]
    [InlineData("169.254.169.254", false)]
    [InlineData("fe80::1", false)]
    [InlineData("10.0.0.5", true)]
    [InlineData("192.168.1.20", true)]
    [InlineData("93.184.216.34", true)]
    public void TheServerNeverConnectsToLoopbackOrLinkLocalAddresses(string address, bool allowed) =>
        Assert.Equal(allowed, TcpPackingScaleClient.IsAllowed(IPAddress.Parse(address)));

    [Fact]
    public async Task AnEndpointThatIsMalformedOrOnTheLoopback_IsNotRead()
    {
        var client = new TcpPackingScaleClient();

        Assert.Null(await client.ReadLineAsync("nocolon", Timeout, CancellationToken.None));
        Assert.Null(await client.ReadLineAsync(":4001", Timeout, CancellationToken.None));
        Assert.Null(await client.ReadLineAsync("host:notaport", Timeout, CancellationToken.None));
        Assert.Null(await client.ReadLineAsync("host:70000", Timeout, CancellationToken.None));
        Assert.Null(await client.ReadLineAsync("127.0.0.1:9", Timeout, CancellationToken.None));
        Assert.Null(await client.ReadLineAsync("name.invalid:9", Timeout, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => client.ReadLineAsync(" ", Timeout, CancellationToken.None));
    }

    [Fact]
    public async Task TheFirstLineOfAReachableScale_IsRead()
    {
        var address = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Select(a => a.Address)
            .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && TcpPackingScaleClient.IsAllowed(a));
        if (address is null)
        {
            return;
        }

        using var listener = new TcpListener(address, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serving = Task.Run(async () =>
        {
            using var connection = await listener.AcceptTcpClientAsync();
            var bytes = Encoding.ASCII.GetBytes("ST,GS, 1.500kg\r\n");
            await connection.GetStream().WriteAsync(bytes);
        });

        var line = await new TcpPackingScaleClient().ReadLineAsync(Endpoint(address, port), Timeout, CancellationToken.None);
        await serving;

        Assert.Equal("ST,GS, 1.500kg\r\n", line);
    }

    [Fact]
    public async Task AScaleThatSendsNothing_IsGivenUpAfterTheTimeout_AndACancellationIsHonoured()
    {
        var address = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Select(a => a.Address)
            .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && TcpPackingScaleClient.IsAllowed(a));
        if (address is null)
        {
            return;
        }

        using var listener = new TcpListener(address, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var client = new TcpPackingScaleClient();

        var silent = await client.ReadLineAsync(Endpoint(address, port), TimeSpan.FromMilliseconds(300), CancellationToken.None);
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        Assert.Null(silent);
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.ReadLineAsync(Endpoint(address, port), Timeout, cancelled.Token));
    }

    private static string Endpoint(IPAddress address, int port) => string.Create(CultureInfo.InvariantCulture, $"{address}:{port}");
}
