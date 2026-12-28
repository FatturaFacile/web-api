// <copyright file="FiscalPrinterDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>What happens to a receipt when the printer is silent, unreachable or behind the local bridge.</summary>
/// <param name="factory">The API factory with the network transport.</param>
public sealed class FiscalPrinterDeliveryTests(NetworkFiscalApiFactory factory) : IClassFixture<NetworkFiscalApiFactory>
{
    private const string Devices = FiscalWorldSupport.Root + "/devices";
    private const string Receipts = FiscalWorldSupport.Root + "/receipts";

    /// <summary>A document that may have printed is never sent again; one that certainly did not can be.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnknownOutcome_IsNotPrintedAgain()
    {
        var world = await factory.SeedFiscalAsync("FiscalDelivery");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var slow = await client.CreateAsync(Devices, Device("slow.lan"));
        var off = await client.CreateAsync(Devices, Device("off.lan"));
        var before = factory.Printer.Receipts;

        using var silent = await client.PostKeyedAsync(Receipts, Sale(slow.Id()), "delivery-0001");
        using var retried = await client.PostKeyedAsync(Receipts, Sale(slow.Id()), "delivery-0001");
        var afterSilent = factory.Printer.Receipts;
        using var unreachable = await client.PostKeyedAsync(Receipts, Sale(off.Id()), "delivery-0002");
        using var pending = await client.GetAtAsync($"{Receipts}?transmission_status=Pending&fiscal_device_id={slow.Id()}");
        var row = (await pending.DataAsync())[0];
        using var confirmed = await client.PostAsJsonAsync($"{Receipts}/{row.Id()}/confirm", new { raw_device_response = "<CustomResponse success=\"true\"/>" });
        using var replayed = await client.PostKeyedAsync(Receipts, Sale(slow.Id()), "delivery-0001");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, silent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retried.StatusCode);
        Assert.Equal(before + 1, afterSilent);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreachable.StatusCode);
        Assert.Equal("Sent", (await confirmed.DataAsync()).GetProperty("transmission_status").GetString());
        Assert.Equal(row.Id(), (await replayed.DataAsync()).Id());
        Assert.Equal(before + 1, factory.Printer.Receipts);
    }

    /// <summary>A serial printer leaves the receipt pending with its payload until the bridge confirms it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Bridge_ConfirmsPendingReceipts()
    {
        var world = await factory.SeedFiscalAsync("FiscalBridge");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var device = await client.CreateAsync(Devices, Device("COM3"));

        var receipt = await (await client.PostKeyedAsync(Receipts, Sale(device.Id()), "bridge-key-01")).DataAsync();
        var again = await (await client.PostKeyedAsync(Receipts, Sale(device.Id()), "bridge-key-01")).DataAsync();
        using var unreadable = await client.PostAsJsonAsync($"{Receipts}/{receipt.Id()}/confirm", new { raw_device_response = "??" });
        using var refused = await client.PostAsJsonAsync($"{Receipts}/{receipt.Id()}/confirm", new { raw_device_response = "<CustomResponse success=\"false\"/>" });

        Assert.Equal("Pending", receipt.GetProperty("transmission_status").GetString());
        Assert.NotNull(receipt.GetProperty("raw_request_payload").GetString());
        Assert.Equal(receipt.Id(), again.Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreadable.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
    }

    private static object Sale(string device) =>
        new { fiscal_device_id = device, lines = new[] { new { description = "Coffee", quantity = 1m, unit_price = 1m, tax_rate = 22m } } };

    private static object Device(string address) =>
        new { name = address, country_code = "IT", driver_protocol = "CustomProtocol", matricola_rt = "99IEC000123", ip_address_or_serial_port = address };
}
