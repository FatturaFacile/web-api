// <copyright file="QuotesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the quote HTTP tests.
/// </summary>
public static class QuotesTestSupport
{
    public const string Root = "/api/v1/sales/quotes";

    public const string PngBase64 = "iVBORw0KGgoAAQ==";

    public static object Body(Guid contact, string date = "2026-03-01", string? validUntil = null, string description = "Widget", decimal quantity = 2m, decimal unitPrice = 50m) => new
    {
        contact_id = contact,
        date,
        currency = "EUR",
        valid_until = validUntil,
        notes = "Thanks",
        items = new[]
        {
            new
            {
                description,
                quantity,
                unit_price = unitPrice,
                tax_rate = 22m,
                cost_price = 30m,
                labor_cost = 5m,
            },
        },
    };

    public static Task<JsonElement> CreateQuoteAsync(this HttpClient client, Guid contact, string date = "2026-03-01", string? validUntil = null, string description = "Widget")
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateQuoteCoreAsync(client, Body(contact, date, validUntil, description));
    }

    public static Task<JsonElement> PatchQuoteAsync(this HttpClient client, string id, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PatchQuoteCoreAsync(client, id, body);
    }

    private static async Task<JsonElement> CreateQuoteCoreAsync(HttpClient client, object body) =>
        (await client.CreateAsync(Root, body)).GetProperty("data");

    private static async Task<JsonElement> PatchQuoteCoreAsync(HttpClient client, string id, object body)
    {
        using var response = await client.PatchAsJsonAsync($"{Root}/{id}", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    /// <summary>
    /// Boots the API with a conversion gateway that always succeeds.
    /// </summary>
    public sealed class ConvertingFactory : ApiFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            base.ConfigureWebHost(builder);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IQuoteConversionGateway>();
                services.AddScoped<IQuoteConversionGateway, FakeGateway>();
            });
        }
    }

    public sealed class FakeGateway : IQuoteConversionGateway
    {
        public Task<QuoteConversionOutcome> ConvertToOrderAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken) => Outcome("order", quote);

        public Task<QuoteConversionOutcome> CreateDeliveryNoteAsync(Quote quote, IReadOnlyList<QuoteItem> items, QuoteDeliveryNoteRequest transport, CancellationToken cancellationToken) => Outcome("delivery_note", quote);

        public Task<QuoteConversionOutcome> CreateInvoiceAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken) => Outcome("invoice", quote);

        private static Task<QuoteConversionOutcome> Outcome(string kind, Quote quote) =>
            Task.FromResult(new QuoteConversionOutcome(Guid.CreateVersion7(), JsonSerializer.SerializeToElement(new { kind, quote_id = quote.Id })));
    }
}
