// <copyright file="FiscalTerminalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Terminal payments and their anonymous callback with the simulated transport.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalTerminalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Secret = "0123456789abcdef-webhook";
    private const string Devices = FiscalWorldSupport.Root + "/devices";
    private const string Payments = FiscalWorldSupport.Root + "/payment-terminal-transactions";
    private const string Callbacks = "/api/v1/fiscal-printer-callbacks/payment-terminal-transactions";

    /// <summary>A payment is approved on the next check, declined on ".13", cancellable while open and private to its tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Payments_FollowTheTerminal()
    {
        var world = await factory.SeedFiscalAsync("FiscalTerminal");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        using var anonymous = factory.CreateClient();
        var device = await client.CreateAsync(Devices, Device("WorldlineEp2"));
        var bare = await client.CreateAsync(Devices, new { name = "Bare", country_code = "IT", driver_protocol = "CustomProtocol", matricola_rt = "99IEC000124", ip_address_or_serial_port = "192.168.1.21" });

        using var unauthenticated = await anonymous.PostAsJsonAsync(Payments, Payment(device.Id(), 10m));
        using var readOnly = await reader.PostAsJsonAsync(Payments, Payment(device.Id(), 10m));
        using var invalid = await client.PostAsJsonAsync(Payments, Payment(device.Id(), 0m));
        using var unconfigured = await client.PostAsJsonAsync(Payments, Payment(bare.Id(), 10m));
        using var started = await client.PostAsJsonAsync(Payments, Payment(device.Id(), 10m));
        var payment = await started.DataAsync();
        var item = $"{Payments}/{payment.Id()}";
        using var hidden = await foreign.GetAtAsync(item);
        using var approved = await reader.GetAtAsync(item);
        using var cancelFinal = await client.PostAsJsonAsync(item + "/cancel", new { });
        var declined = await client.CreateAsync(Payments, Payment(device.Id(), 10.13m));
        using var refused = await client.GetAtAsync($"{Payments}/{declined.Id()}");
        var open = await client.CreateAsync(Payments, Payment(device.Id(), 5m));
        using var cancelled = await client.PostAsJsonAsync($"{Payments}/{open.Id()}/cancel", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.Created, started.StatusCode);
        Assert.Equal("AwaitingCustomer", payment.GetProperty("status").GetString());
        Assert.Equal("EUR", payment.GetProperty("currency").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("Approved", (await approved.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelFinal.StatusCode);
        Assert.Equal("Declined", (await refused.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("Cancelled", (await cancelled.DataAsync()).GetProperty("status").GetString());
    }

    /// <summary>Only a fresh signature of the device secret for this very payment is accepted, and a completed payment never changes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Callback_IsSigned_AndReplayProof()
    {
        var world = await factory.SeedFiscalAsync("FiscalCallback");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var device = await client.CreateAsync(Devices, Device("TwintQr"));
        var payment = await client.CreateAsync(Payments, Payment(device.Id(), 12m));
        var other = await client.CreateAsync(Payments, Payment(device.Id(), 13m));
        var id = Guid.Parse(payment.Id());
        const string Approval = /*lang=json,strict*/ "{\"status\":\"Approved\",\"masked_pan\":\"4111111111114242\"}";
        const string Denial = /*lang=json,strict*/ "{\"status\":\"Declined\"}";
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        using var unsigned = await SendAsync(anonymous, id, Approval, timestamp: null, signature: null);
        using var forged = await SendAsync(anonymous, id, Approval, now, Sign("another-secret-0123456789", now, id, Approval));
        using var stale = await SendAsync(anonymous, id, Approval, now - 3600, Sign(Secret, now - 3600, id, Approval));
        using var unknown = await SendAsync(anonymous, Guid.CreateVersion7(), Approval, now, Sign(Secret, now, id, Approval));
        using var moved = await SendAsync(anonymous, Guid.Parse(other.Id()), Approval, now, Sign(Secret, now, id, Approval));
        using var accepted = await SendAsync(anonymous, id, Approval, now, Sign(Secret, now, id, Approval));
        using var late = await SendAsync(anonymous, id, Denial, now, Sign(Secret, now, id, Denial));
        using var shown = await client.GetAtAsync($"{Payments}/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, stale.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, moved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.Equal("Approved", (await late.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("************4242", (await shown.DataAsync()).GetProperty("masked_pan").GetString());
    }

    private static object Device(string provider) => new
    {
        name = "Till " + provider,
        country_code = "IT",
        driver_protocol = "CustomProtocol",
        matricola_rt = "99IEC000123",
        ip_address_or_serial_port = "192.168.1.20",
        payment_terminal_config = new { provider, terminal_id = "T1", host = "192.168.1.40" },
        driver_config = new { webhook_secret = Secret },
    };

    private static object Payment(object device, decimal amount) => new { fiscal_device_id = device, amount };

    private static string Sign(string secret, long timestamp, Guid id, string body) =>
        TerminalCallbackSignature.Sign(secret, timestamp.ToString(CultureInfo.InvariantCulture), id, Encoding.UTF8.GetBytes(body));

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, Guid id, string body, long? timestamp, string? signature)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"{Callbacks}/{id}", UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        if (timestamp is { } seconds)
        {
            request.Headers.Add("X-Timestamp", seconds.ToString(CultureInfo.InvariantCulture));
        }

        if (signature is not null)
        {
            request.Headers.Add("X-Signature", signature);
        }

        return await client.SendAsync(request);
    }
}
