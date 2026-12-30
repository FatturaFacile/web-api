// <copyright file="FiscalPrinterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Fiscal devices and receipts over HTTP with the simulated transport.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalPrinterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Devices = FiscalWorldSupport.Root + "/devices";
    private const string Receipts = FiscalWorldSupport.Root + "/receipts";

    /// <summary>Devices are validated, guarded against unsafe addresses, and private to their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Devices_AreManaged_Guarded_AndTenantIsolated()
    {
        var world = await factory.SeedFiscalAsync("FiscalDevices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        using var anonymous = factory.CreateClient();

        using var unauthenticated = await anonymous.GetAsync(new Uri(Devices, UriKind.Relative));
        using var forbidden = await denied.GetAtAsync(Devices);
        using var readOnly = await reader.PostAsJsonAsync(Devices, Italian("192.168.1.20"));
        using var invalid = await client.PostAsJsonAsync(Devices, new { country_code = "DE" });
        using var loopback = await client.PostAsJsonAsync(Devices, Italian("127.0.0.1"));
        using var metadata = await client.PostAsJsonAsync(Devices, Italian("169.254.169.254"));
        using var mismatch = await client.PostAsJsonAsync(Devices, new { name = "X", country_code = "IT", driver_protocol = "SwissEscPos" });
        using var cloud = await client.PostAsJsonAsync(Devices, new { name = "C", country_code = "IT", driver_protocol = "AdeCloudDocumentoCommerciale", driver_config = new { ade_base_url = "https://localhost/api" } });
        var device = await client.CreateAsync(Devices, Italian("192.168.1.20"));
        var item = $"{Devices}/{device.Id()}";
        using var secret = await client.PutAsJsonAsync(item, new { name = "Front", driver_config = new { terminal_api_key = "k-123456" } });
        using var listed = await reader.GetAtAsync(Devices + "?q=front&country_code=IT");
        using var options = await reader.GetAtAsync(FiscalWorldSupport.Root + "/options");
        using var tested = await client.PostAsJsonAsync(item + "/test-connection", new { });
        using var status = await reader.GetAtAsync(item + "/status");
        using var hidden = await foreign.GetAtAsync(item);
        using var hiddenStatus = await foreign.GetAtAsync(item + "/status");
        using var foreignDelete = await foreign.DeleteAsync(new Uri(item, UriKind.Relative));
        using var deleted = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var gone = await client.GetAtAsync(item);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, loopback.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, metadata.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cloud.StatusCode);
        var changed = await secret.DataAsync();
        Assert.True(changed.GetProperty("has_driver_config").GetBoolean());
        Assert.DoesNotContain("k-123456", changed.GetRawText(), StringComparison.Ordinal);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, options.StatusCode);
        Assert.True((await tested.DataAsync()).GetProperty("reachable").GetBoolean());
        Assert.Equal("Online", (await status.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenStatus.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A sale is printed once per key and per order, returned up to its total and voided once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Receipts_ArePrintedOnce_AndReversedWithinLimits()
    {
        var world = await factory.SeedFiscalAsync("FiscalReceipts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        var device = await client.CreateAsync(Devices, Italian("192.168.1.20"));
        var order = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new PosOrder { PosSessionId = Guid.NewGuid(), ClientOfflineUuid = Guid.NewGuid(), Status = PosOrderStatuses.Paid };
            row.AssignTenant(world.Tenant);
            _ = ctx.Set<PosOrder>().Add(row);
            var line = new PosOrderLine { PosOrderId = row.Id, ProductId = Guid.NewGuid(), Description = "Coffee", Quantity = 2m, UnitPriceNet = 10m, VatRate = 22m };
            line.AssignTenant(world.Tenant);
            _ = ctx.Set<PosOrderLine>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        // The stored lines of the order are printed, whatever the request says.
        var sale = new { fiscal_device_id = device.Id(), pos_order_id = order, lines = new[] { Line(9m) } };

        using var preview = await reader.PostAsJsonAsync(Receipts + "/preview", sale);
        using var keyless = await client.PostAsJsonAsync(Receipts, sale);
        using var readOnly = await reader.PostKeyedAsync(Receipts, sale, "sale-key-0001");
        using var first = await client.PostKeyedAsync(Receipts, sale, "sale-key-0001");
        using var retried = await client.PostKeyedAsync(Receipts, sale, "sale-key-0001");
        using var twice = await client.PostKeyedAsync(Receipts, sale, "sale-key-0002");
        var receipt = await first.DataAsync();
        var item = $"{Receipts}/{receipt.Id()}";
        using var hidden = await foreign.GetAtAsync(item);
        using var foreignVoid = await foreign.PostKeyedAsync(item + "/void", new { }, "void-key-0000");
        using var confirm = await client.PostAsJsonAsync(item + "/confirm", new { raw_device_response = "OK" });
        using var partial = await client.PostKeyedAsync(item + "/return", new { lines = new[] { Line(1m) } }, "return-key-01");
        using var partialAgain = await client.PostKeyedAsync(item + "/return", new { lines = new[] { Line(1m) } }, "return-key-01");
        using var tooMuch = await client.PostKeyedAsync(item + "/return", new { lines = new[] { Line(2m) } }, "return-key-02");
        using var voidAfterReturn = await client.PostKeyedAsync(item + "/void", new { reason = "x" }, "void-key-0001");
        using var listed = await reader.GetAtAsync($"{Receipts}?fiscal_device_id={device.Id()}&per_page=10");
        using var shown = await reader.GetAtAsync(item);
        using var openDay = await client.DeleteAsync(new Uri($"{Devices}/{device.Id()}", UriKind.Relative));
        var second = new { fiscal_device_id = device.Id(), lines = new[] { Line(1m) } };
        using var other = await client.PostKeyedAsync(Receipts, second, "sale-key-0003");
        var otherItem = $"{Receipts}/{(await other.DataAsync()).Id()}";
        using var voided = await client.PostKeyedAsync(otherItem + "/void", new { reason = "wrong" }, "void-key-0002");
        using var voidedAgain = await client.PostKeyedAsync(otherItem + "/void", new { reason = "wrong" }, "void-key-0003");

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, keyless.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("Simulated", receipt.GetProperty("transmission_status").GetString());
        Assert.Equal(1, receipt.GetProperty("receipt_progressive_number").GetInt32());
        Assert.Equal(24.4m, receipt.GetProperty("total_amount").GetDecimal());
        Assert.Equal(receipt.Id(), (await retried.DataAsync()).Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignVoid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        Assert.Equal((await partial.DataAsync()).Id(), (await partialAgain.DataAsync()).Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, voidAfterReturn.StatusCode);
        Assert.Equal(2, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, openDay.StatusCode);
        Assert.Equal(HttpStatusCode.Created, voided.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, voidedAgain.StatusCode);
    }

    private static object Line(decimal quantity) => new { description = "Coffee", quantity, unit_price = 10m, tax_rate = 22m };

    private static object Italian(string address) =>
        new { name = "Counter", country_code = "IT", driver_protocol = "CustomProtocol", matricola_rt = "99IEC000123", ip_address_or_serial_port = address };
}
