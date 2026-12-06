// <copyright file="ProcurementFulfilmentTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Builds the requests and reads the stored state of the purchase order fulfilment tests (close, reopen, dispatches,
/// confirmations, reminders, goods receipts and returns).
/// </summary>
public static class ProcurementFulfilmentTestSupport
{
    /// <summary>
    /// Builds the path of an order-scoped fulfilment route.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="tail">The part after the order identifier.</param>
    /// <returns>The relative path.</returns>
    public static string OrderPath(Guid order, string tail) => $"{OrdersRoot}/{order}/{tail}";

    /// <summary>
    /// Builds a valid goods receipt body that receives the quantity of one order line.
    /// </summary>
    /// <param name="lineId">The order line.</param>
    /// <param name="quantity">The received quantity.</param>
    /// <returns>The JSON body.</returns>
    public static object ReceiptBody(Guid lineId, decimal quantity) => new
    {
        supplier_delivery_note_ref = "DN-1",
        received_date = DateText(0),
        lines = new[] { new { purchase_order_line_id = lineId, quantity_received = quantity } },
    };

    /// <summary>
    /// Builds a valid return body that returns the quantity of one order line.
    /// </summary>
    /// <param name="lineId">The order line.</param>
    /// <param name="quantity">The returned quantity.</param>
    /// <param name="returnType">The return type, or <see langword="null"/> for the default.</param>
    /// <returns>The JSON body.</returns>
    public static object ReturnBody(Guid lineId, decimal quantity, string? returnType = null) => new
    {
        return_date = DateText(0),
        return_type = returnType,
        lines = new[] { new { purchase_order_line_id = lineId, quantity_returned = quantity } },
    };

    /// <summary>
    /// Posts a JSON body, asserts the status and returns the "data" member of the response.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data member.</returns>
    public static Task<JsonElement> PostForDataAsync(this HttpClient client, string path, object body, HttpStatusCode expected)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostDataCoreAsync(client, path, body, expected);
    }

    /// <summary>
    /// Posts a request without any content.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostNoBodyAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsync(new Uri(path, UriKind.Relative), new StringContent(string.Empty, Encoding.UTF8, "application/json"));
    }

    /// <summary>
    /// Posts raw text as a JSON body.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <param name="text">The raw body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostRawBodyAsync(this HttpClient client, string path, string text)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsync(new Uri(path, UriKind.Relative), new StringContent(text, Encoding.UTF8, "application/json"));
    }

    /// <summary>
    /// Reads the stored quantities of an order line.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lineId">The line.</param>
    /// <returns>The quantities, the confirmed quantity, the unit price and the closed flag.</returns>
    public static Task<(decimal Received, decimal Returned, decimal? Confirmed, decimal UnitPrice, bool IsClosed)> LineStateAsync(this ApiFactory factory, Guid lineId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var line = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().SingleAsync(l => l.Id == lineId);
            return (line.QuantityReceived, line.QuantityReturned, line.QuantityConfirmed, line.UnitPrice, line.IsClosed);
        });
    }

    /// <summary>
    /// Reads the stored money totals of an order.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>The net, tax and gross amounts.</returns>
    public static Task<(decimal Net, decimal Tax, decimal Gross)> OrderTotalsAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().SingleAsync(o => o.Id == orderId);
            return (order.NetAmount, order.TaxAmount, order.TotalAmount);
        });
    }

    /// <summary>
    /// Reads the reminder and dispatch figures stored on an order.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>The reminder count, the dispatch channel and the supplier confirmation number.</returns>
    public static Task<(int ReminderCount, string? DispatchChannel, string? ConfirmationNumber)> OrderFulfilmentStateAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().SingleAsync(o => o.Id == orderId);
            return (order.ReminderCount, order.DispatchChannel, order.SupplierConfirmationNumber);
        });
    }

    private static async Task<JsonElement> PostDataCoreAsync(HttpClient client, string path, object body, HttpStatusCode expected)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
