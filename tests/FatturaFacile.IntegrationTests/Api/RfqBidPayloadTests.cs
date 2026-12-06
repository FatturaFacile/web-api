// <copyright file="RfqBidPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RfqBidPayloadTests
{
    private static readonly Guid Line = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsAJsonBody()
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes($$"""{ "action": "draft", "supplier_quote_reference": "Q", "currency_code": "CHF", "exchange_rate_to_rfq": "0.95", "payment_terms_days": 30, "incoterms": "DAP", "shipping_cost": 5, "customs_duty_percent": 2, "insurance_cost": 1, "other_landed_charges": 3, "valid_until": "2027-01-01", "general_notes": "n", "lines": [ { "rfq_line_id": "{{Line}}", "is_no_bid": false, "quoted_quantity": 4, "unit_price": "2.5", "discount_percent": 10, "lead_time_days": 6, "promised_delivery_date": "2027-01-10", "supplier_notes": "ok", "tax_rate": 22 } ] }"""));
        context.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.9");
        context.Request.Headers.UserAgent = "tests/1.0";

        var command = await RfqBidPayload.ParseAsync("token", context.Request, new PassThrough(), CancellationToken.None);

        Assert.Equal(("token", "draft", "Q", "CHF"), (command.Token, command.Action, command.QuoteReference, command.Currency));
        Assert.Equal((0.95m, 30, 5m, 2m, 1m, 3m), (command.ExchangeRateToRfq, command.PaymentTermsDays, command.ShippingCost, command.CustomsDutyPercent, command.InsuranceCost, command.OtherLandedCharges));
        Assert.Equal(("203.0.113.9", "tests/1.0"), (command.IpAddress, command.UserAgent));
        Assert.False(command.IsFinal);
        var line = Assert.Single(command.Lines);
        Assert.Equal((Line, 4m, 2.5m, 10m, 6, 22m), (line.RfqLineId, line.QuotedQuantity, line.UnitPrice, line.DiscountPercent, line.LeadTimeDays, line.TaxRate));
        Assert.Equal(new DateOnly(2027, 1, 10), line.PromisedDeliveryDate);
        Assert.Null(command.QuoteAttachment);
    }

    [Fact]
    public async Task Parse_ReadsAMultipartFormWithTheQuoteFile()
    {
        const string boundary = "b";
        var body = $"--{boundary}\r\nContent-Disposition: form-data; name=\"action\"\r\n\r\nsubmit\r\n"
            + $"--{boundary}\r\nContent-Disposition: form-data; name=\"lines\"\r\n\r\n[{{\"rfq_line_id\":\"{Line}\",\"unit_price\":3}}]\r\n"
            + $"--{boundary}\r\nContent-Disposition: form-data; name=\"quote_attachment\"; filename=\"quote.pdf\"\r\nContent-Type: application/pdf\r\n\r\n%PDF\r\n"
            + $"--{boundary}--\r\n";
        var context = new DefaultHttpContext();
        context.Request.ContentType = "multipart/form-data; boundary=" + boundary;
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));

        var command = await RfqBidPayload.ParseAsync("token", context.Request, new PassThrough(), CancellationToken.None);

        Assert.True(command.IsFinal);
        Assert.Equal(3m, command.Lines[0].UnitPrice);
        Assert.Equal("quote.pdf", command.QuoteAttachment!.FileName);
        Assert.Null(command.IpAddress);
        Assert.Null(command.UserAgent);
    }

    [Fact]
    public async Task Parse_TreatsABodyThatIsNotJsonAsEmpty()
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("not json"));

        var command = await RfqBidPayload.ParseAsync("token", context.Request, new PassThrough(), CancellationToken.None);

        Assert.Empty(command.Lines);
        Assert.Null(command.Action);
    }

    [Fact]
    public Task Parse_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => RfqBidPayload.ParseAsync("token", null!, new PassThrough(), CancellationToken.None));

    private sealed class PassThrough : AbstractValidator<SubmitRfqBidCommand>;
}
