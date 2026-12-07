// <copyright file="Us1099TestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the US 1099 HTTP tests: the routes, body builders and calls that create recipients and payments through the API, and
/// the seeding of supplier payments.
/// </summary>
public static class Us1099TestSupport
{
    /// <summary>
    /// The route of the 1099 endpoints.
    /// </summary>
    public const string Us1099Root = Root + "/us-1099";

    /// <summary>
    /// The route of the recipients.
    /// </summary>
    public const string Us1099RecipientsRoot = Us1099Root + "/recipients";

    /// <summary>
    /// The route of the payments.
    /// </summary>
    public const string Us1099PaymentsRoot = Us1099Root + "/payments";

    /// <summary>
    /// The route of the summary.
    /// </summary>
    public const string Us1099SummaryRoot = Us1099Root + "/summary";

    /// <summary>
    /// The route of the supplier payments that can still be reported.
    /// </summary>
    public const string Us1099SupplierPaymentsRoot = Us1099Root + "/supplier-payments";

    /// <summary>
    /// Builds the body of a recipient.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="tin">The taxpayer identification number, or <see langword="null"/>.</param>
    /// <returns>The body.</returns>
    public static object RecipientBody(string name = "Acme Consulting", string? tin = "12-3456789") => new
    {
        name,
        business_name = name + " LLC",
        tin_type = "ein",
        tin,
        address_line = "1 Main St",
        city = "Austin",
        state = "tx",
        zip = "78701",
        default_form = "1099-NEC",
        is_exempt = false,
        w9_received_on = "2026-01-05",
    };

    /// <summary>
    /// Builds the body of a payment.
    /// </summary>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="paidOn">The day of the payment.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="form">The form.</param>
    /// <param name="box">The box.</param>
    /// <returns>The body.</returns>
    public static object PaymentBody(string recipientId, string paidOn = "2026-03-10", decimal amount = 700m, string form = "1099-NEC", string box = "1") => new
    {
        recipient_id = recipientId,
        paid_on = paidOn,
        amount,
        form_type = form,
        box,
        payment_method = "check",
        reference = "REF-1",
    };

    /// <summary>
    /// Creates a recipient through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The recipient.</returns>
    public static Task<JsonElement> CreateRecipientAsync(this HttpClient client, object body) => client.CreateAsync(Us1099RecipientsRoot, body);

    /// <summary>
    /// Creates a payment through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The payment.</returns>
    public static Task<JsonElement> CreatePaymentAsync(this HttpClient client, object body) => client.CreateAsync(Us1099PaymentsRoot, body);

    /// <summary>
    /// Reads the sorted field names of the "errors" object of a response.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <returns>The field names.</returns>
    public static Task<IReadOnlyList<string>> Us1099ErrorKeysAsync(HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ErrorKeysCoreAsync(response);
    }

    /// <summary>
    /// Adds a supplier invoice with a supplier payment of it to a tenant.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="paidAt">The day of the payment.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="currency">The currency of the payment.</param>
    /// <param name="type">The type of the payment.</param>
    /// <returns>The identifier of the supplier payment.</returns>
    public static Task<Guid> AddSupplierPaymentAsync(this ApiFactory factory, Guid tenantId, DateOnly paidAt, decimal amount, string number = "FT-1", string? currency = "USD", string type = SupplierPayment.PaymentType)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddSupplierPaymentCoreAsync(factory, tenantId, paidAt, amount, number, currency, type);
    }

    private static async Task<Guid> AddSupplierPaymentCoreAsync(ApiFactory factory, Guid tenantId, DateOnly paidAt, decimal amount, string number, string? currency, string type)
    {
        var supplier = await factory.AddContactAsync(tenantId, "Supplier " + number, ContactTypes.Supplier);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(supplier, number, new DateOnly(2026, 2, 20));
            invoice.AssignTenant(tenantId);
            invoice.SetKind("TD01", "EUR");
            invoice.SetAmounts(1220m, 1000m, 220m, 0m, 0m, 0m);
            ctx.PassiveInvoices.Add(invoice);
            var payment = new SupplierPayment(invoice.Id, amount, paidAt, type);
            payment.SetDetails(currency, "REF-1", notes: null);
            payment.AssignTenant(tenantId);
            ctx.SupplierPayments.Add(payment);
            _ = await ctx.SaveChangesAsync();
            return payment.Id;
        });
    }

    private static async Task<IReadOnlyList<string>> ErrorKeysCoreAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
}
