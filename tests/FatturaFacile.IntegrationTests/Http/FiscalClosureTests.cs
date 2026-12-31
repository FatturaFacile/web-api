// <copyright file="FiscalClosureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Z closures over HTTP with the simulated transport.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalClosureTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Devices = FiscalWorldSupport.Root + "/devices";
    private const string Closures = FiscalWorldSupport.Root + "/closures";

    /// <summary>A day is closed once, listed with its figures, downloaded as XML and private to its tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Day_IsClosedOnce_AndPrivate()
    {
        var world = await factory.SeedFiscalAsync("FiscalClosures");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        using var anonymous = factory.CreateClient();
        var device = await client.CreateAsync(Devices, new { name = "Counter", country_code = "IT", driver_protocol = "CustomProtocol", matricola_rt = "99IEC000123", ip_address_or_serial_port = "192.168.1.20" });
        var close = $"{Devices}/{device.Id()}/z-closure";
        var sale = new { fiscal_device_id = device.Id(), lines = new[] { new { description = "Coffee", quantity = 1m, unit_price = 10m, tax_rate = 22m } } };
        using var printed = await client.PostKeyedAsync(FiscalWorldSupport.Root + "/receipts", sale, "closure-sale-01");

        using var unauthenticated = await anonymous.PostAsJsonAsync(close, new { });
        using var readOnly = await reader.PostAsJsonAsync(close, new { });
        using var forbidden = await denied.GetAtAsync(Closures);
        using var stranger = await foreign.PostAsJsonAsync(close, new { });
        using var future = await client.PostAsJsonAsync(close, new { closure_date = "2999-01-01" });
        using var closed = await client.PostAsJsonAsync(close, new { });
        using var again = await client.PostAsJsonAsync(close, new { });
        var closure = await closed.DataAsync();
        var item = $"{Closures}/{closure.Id()}";
        using var listed = await reader.GetAtAsync($"{Closures}?fiscal_device_id={device.Id()}&transmission_status=Transmitted");
        using var badFilter = await reader.GetAtAsync(Closures + "?transmission_status=Nope");
        using var shown = await reader.GetAtAsync(item);
        using var xml = await reader.GetAtAsync(item + "/xml");
        using var hidden = await foreign.GetAtAsync(item);
        using var hiddenXml = await foreign.GetAtAsync(item + "/xml");
        using var retry = await client.PostAsJsonAsync(item + "/retry-transmission", new { });
        using var readOnlyRetry = await reader.PostAsJsonAsync(item + "/retry-transmission", new { });

        Assert.Equal(HttpStatusCode.Created, printed.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(1, closure.GetProperty("z_report_number").GetInt32());
        Assert.Equal(12.2m, closure.GetProperty("total_amount").GetDecimal());
        Assert.Equal("Transmitted", closure.GetProperty("transmission_status").GetString());
        Assert.NotNull(closure.GetProperty("corrispettivi_register_entry_id").GetString());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Contains("COR10", await xml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenXml.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retry.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyRetry.StatusCode);
    }

    /// <summary>A Swiss closure has no tax channel and is accepted at once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SwissClosure_IsAccepted()
    {
        var world = await factory.SeedFiscalAsync("FiscalSwissClosure");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var device = await client.CreateAsync(Devices, new { name = "Kasse", country_code = "CH", driver_protocol = "SwissEscPos", uid_mwst = "CHE-116.281.710", ip_address_or_serial_port = "192.168.1.30" });

        using var closed = await client.PostAsJsonAsync($"{Devices}/{device.Id()}/z-closure", new { });

        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal("Accepted", (await closed.DataAsync()).GetProperty("transmission_status").GetString());
    }
}
