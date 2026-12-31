// <copyright file="ToolQrTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The QR utilities of the "Tools" section over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ToolQrTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tools = "/api/v1/tools";

    /// <summary>Every member builds the contents; invalid input and anonymous callers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contents_AreAvailableToMembers()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsQr");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient();
        var code = new { kind = "wifi", ssid = "Office", password = "secret-1" };
        var slip = new
        {
            creditor = new { name = "Test SA", postal_code = "6900", town = "Lugano" },
            iban = "CH4431999123000889012",
            currency = "CHF",
            amount = 12.5m,
            auto_reference = "202601010000000001",
        };

        using var content = await member.PostJsonAsync($"{Tools}/qr-generator/calculate", code);
        using var card = await member.PostJsonAsync($"{Tools}/vcard-qr/calculate", new { first_name = "Anna", last_name = "Rossi", postal_code = "6900" });
        using var payment = await member.PostJsonAsync($"{Tools}/qr-payment-slip/calculate", slip);
        using var badKind = await member.PostJsonAsync($"{Tools}/qr-generator/calculate", new { kind = "other" });
        using var badCurrency = await member.PostJsonAsync($"{Tools}/qr-payment-slip/calculate", new { currency = "USD" });
        using var unsigned = await anonymous.PostJsonAsync($"{Tools}/qr-generator/calculate", code);

        Assert.Equal("WIFI:T:WPA;S:Office;P:secret-1;;", (await content.DataAsync()).GetProperty("payload").GetString());
        var vcard = await card.DataAsync();
        Assert.Equal("Anna-Rossi", vcard.GetProperty("file_name").GetString());
        Assert.True(vcard.GetProperty("printable").GetBoolean());
        var bill = await payment.DataAsync();
        Assert.Equal("QRR", bill.GetProperty("reference_type").GetString());
        Assert.Equal(0, bill.GetProperty("issues").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badKind.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCurrency.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    /// <summary>Cards and slips print as PDF; incomplete ones are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CardsAndSlips_ArePrinted()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsQrPrint");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var cards = await member.PostJsonAsync($"{Tools}/vcard-qr/pdf", new { card = new { company = "Test SA" }, format = "sheet", include_qr = true });
        using var slip = await member.PostJsonAsync($"{Tools}/qr-payment-slip/pdf", new { creditor = new { name = "Test SA", postal_code = "6900", town = "Lugano" }, iban = "CH9300762011623852957", currency = "CHF", language = "it" });
        using var noCard = await member.PostJsonAsync($"{Tools}/vcard-qr/pdf", new { card = new { phone = "1" } });
        using var noSlip = await member.PostJsonAsync($"{Tools}/qr-payment-slip/pdf", new { currency = "CHF" });

        foreach (var response in new[] { cards, slip })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
            var bytes = await response.Content.ReadAsByteArrayAsync();
            Assert.Equal("%PDF"u8.ToArray(), bytes[..4]);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCard.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSlip.StatusCode);
    }
}
