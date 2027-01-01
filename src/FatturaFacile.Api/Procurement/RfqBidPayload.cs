// <copyright file="RfqBidPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Buying;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the bid a supplier submits in the portal (a multipart form or a JSON body).
/// </summary>
public static class RfqBidPayload
{
    /// <summary>
    /// Reads the request of "POST public/rfq-portal/{token}/bid".
    /// </summary>
    /// <param name="token">The invitation token.</param>
    /// <param name="request">The HTTP request.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitRfqBidCommand> ParseAsync(string token, HttpRequest request, IValidator<SubmitRfqBidCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ParseCoreAsync(token, request, validator, cancellationToken);
    }

    private static async Task<SubmitRfqBidCommand> ParseCoreAsync(string token, HttpRequest request, IValidator<SubmitRfqBidCommand> validator, CancellationToken cancellationToken)
    {
        RfqFile? file = null;
        JsonElement body;
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            body = RfqUploads.ToJson(form);
            file = await RfqUploads.ReadAsync(form.Files.GetFile("quote_attachment"), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            body = await ReadJsonAsync(request, cancellationToken).ConfigureAwait(false);
        }

        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines").Value;
        var command = new SubmitRfqBidCommand(token)
        {
            Action = reader.ReadString(body, "action").Value,
            QuoteReference = reader.ReadString(body, "supplier_quote_reference").Value,
            Currency = reader.ReadString(body, "currency_code").Value ?? reader.ReadString(body, "currency").Value,
            ExchangeRateToRfq = reader.ReadDecimal(body, "exchange_rate_to_rfq").Value,
            PaymentTermsDays = reader.ReadInt(body, "payment_terms_days").Value,
            Incoterms = reader.ReadString(body, "incoterms").Value,
            ShippingCost = reader.ReadDecimal(body, "shipping_cost").Value,
            CustomsDutyPercent = reader.ReadDecimal(body, "customs_duty_percent").Value,
            InsuranceCost = reader.ReadDecimal(body, "insurance_cost").Value,
            OtherLandedCharges = reader.ReadDecimal(body, "other_landed_charges").Value,
            ValidUntil = reader.ReadDateOnly(body, "valid_until").Value,
            GeneralNotes = reader.ReadString(body, "general_notes").Value,
            Lines = lines is null ? [] : [.. lines.Select((item, index) => Line(reader, item, index))],
            QuoteAttachment = file,
            IpAddress = RequisitionHttp.Address(request.HttpContext),
            UserAgent = RequisitionHttp.Agent(request.HttpContext),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await request.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static RfqBidLineInput Line(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new RfqBidLineInput
        {
            RfqLineId = reader.ReadGuid(item, "rfq_line_id", key + "rfq_line_id").Value ?? Guid.Empty,
            IsNoBid = reader.ReadBoolean(item, "is_no_bid", key + "is_no_bid").Value ?? false,
            QuotedQuantity = reader.ReadDecimal(item, "quoted_quantity", key + "quoted_quantity").Value,
            UnitPrice = reader.ReadDecimal(item, "unit_price", key + "unit_price").Value,
            DiscountPercent = reader.ReadDecimal(item, "discount_percent", key + "discount_percent").Value,
            LeadTimeDays = reader.ReadInt(item, "lead_time_days", key + "lead_time_days").Value,
            PromisedDeliveryDate = reader.ReadDateOnly(item, "promised_delivery_date", key + "promised_delivery_date").Value,
            MinimumOrderQuantity = reader.ReadDecimal(item, "minimum_order_quantity", key + "minimum_order_quantity").Value,
            SupplierNotes = reader.ReadString(item, "supplier_notes", key + "supplier_notes").Value,
            TaxRate = reader.ReadDecimal(item, "tax_rate", key + "tax_rate").Value,
        };
    }
}
