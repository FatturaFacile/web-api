// <copyright file="FiscalNetworkClosureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Closures and cloud terminals with a fake network.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalNetworkClosureTests(NetworkFiscalApiFactory factory) : IClassFixture<NetworkFiscalApiFactory>
{
    private const string Devices = FiscalWorldSupport.Root + "/devices";
    private const string Payments = FiscalWorldSupport.Root + "/payment-terminal-transactions";

    /// <summary>An unreachable printer records no closure; a Stripe payment is approved by the provider.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnreachablePrinter_AndCloudTerminal()
    {
        var world = await factory.SeedFiscalAsync("FiscalNetwork");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var off = await client.CreateAsync(Devices, new { name = "Off", country_code = "IT", driver_protocol = "CustomProtocol", matricola_rt = "99IEC000125", ip_address_or_serial_port = "off.lan" });
        var card = await client.CreateAsync(Devices, new
        {
            name = "Stripe",
            country_code = "IT",
            driver_protocol = "CustomProtocol",
            matricola_rt = "99IEC000126",
            ip_address_or_serial_port = "192.168.1.22",
            payment_terminal_config = new { provider = "StripeTerminal", reader_id = "tmr_1" },
            driver_config = new { terminal_api_key = "sk_test_fixture" },
        });

        using var failed = await client.PostAsJsonAsync($"{Devices}/{off.Id()}/z-closure", new { });
        using var none = await client.GetAtAsync($"{FiscalWorldSupport.Root}/closures?fiscal_device_id={off.Id()}");
        var payment = await client.CreateAsync(Payments, new { fiscal_device_id = card.Id(), amount = 8m });
        using var polled = await client.GetAtAsync($"{Payments}/{payment.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, failed.StatusCode);
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());
        var approved = await polled.DataAsync();
        Assert.Equal("Approved", approved.GetProperty("status").GetString());
        Assert.Equal("************4242", approved.GetProperty("masked_pan").GetString());
    }
}
