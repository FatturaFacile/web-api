// <copyright file="RfqActionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the JSON bodies of the RFQ actions: award, extend the deadline, cancel, decline and the legacy quote.
/// </summary>
public static class RfqActionPayload
{
    /// <summary>
    /// Reads the body of "POST rfqs/{rfq}/award".
    /// </summary>
    /// <param name="id">The RFQ.</param>
    /// <param name="body">The JSON body (empty allowed).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AwardRfqCommand> ParseAwardAsync(Guid id, JsonElement body, IValidator<AwardRfqCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var mode = reader.ReadString(body, "award_mode").Value;
        var quote = reader.ReadGuid(body, "supplier_quote_id").Value;
        var awards = reader.ReadArray(body, "line_awards").Value;
        var command = new AwardRfqCommand(id)
        {
            AwardMode = mode,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            BidId = reader.ReadGuid(body, "bid_id").Value ?? quote,
            IsLegacyShape = quote is not null && mode is null,
            LineAwards = awards is null ? [] : [.. awards.Select((item, index) => LineAward(reader, item, index))],
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of "POST rfqs/{rfq}/extend-deadline".
    /// </summary>
    /// <param name="id">The RFQ.</param>
    /// <param name="body">The JSON body (empty allowed).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExtendRfqDeadlineCommand> ParseExtendAsync(Guid id, JsonElement body, IValidator<ExtendRfqDeadlineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExtendRfqDeadlineCommand(id, reader.ReadDate(body, "submission_deadline").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of "POST rfqs/{rfq}/cancel".
    /// </summary>
    /// <param name="id">The RFQ.</param>
    /// <param name="body">The JSON body (empty allowed).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelRfqCommand> ParseCancelAsync(Guid id, JsonElement body, IValidator<CancelRfqCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelRfqCommand(id, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of "POST public/rfq-portal/{token}/decline".
    /// </summary>
    /// <param name="token">The invitation token.</param>
    /// <param name="body">The JSON body (empty allowed).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DeclineRfqInvitationCommand> ParseDeclineAsync(string token, JsonElement body, IValidator<DeclineRfqInvitationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DeclineRfqInvitationCommand(token, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of "POST rfqs/{rfq}/quotes".
    /// </summary>
    /// <param name="id">The RFQ.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordLegacyQuoteCommand> ParseQuoteAsync(Guid id, JsonElement body, IValidator<RecordLegacyQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines").Value;
        var command = new RecordLegacyQuoteCommand(id)
        {
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            QuoteReference = reader.ReadString(body, "quote_reference").Value,
            QuoteDate = reader.ReadDateOnly(body, "quote_date").Value,
            ValidUntil = reader.ReadDateOnly(body, "valid_until").Value,
            LeadTimeDays = reader.ReadInt(body, "lead_time_days").Value,
            Notes = reader.ReadString(body, "notes").Value,
            Lines = lines is null ? [] : [.. lines.Select((item, index) => QuoteLine(reader, item, index))],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static RfqLineAward LineAward(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "line_awards." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new RfqLineAward(
            reader.ReadGuid(item, "rfq_line_id", key + "rfq_line_id").Value ?? Guid.Empty,
            reader.ReadGuid(item, "supplier_bid_line_id", key + "supplier_bid_line_id").Value ?? Guid.Empty);
    }

    private static RfqLegacyQuoteLineInput QuoteLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new RfqLegacyQuoteLineInput
        {
            RfqLineId = reader.ReadGuid(item, "rfq_line_id", key + "rfq_line_id").Value ?? Guid.Empty,
            UnitPrice = reader.ReadDecimal(item, "unit_price", key + "unit_price").Value,
            Quantity = reader.ReadDecimal(item, "quantity", key + "quantity").Value,
            TaxRate = reader.ReadDecimal(item, "tax_rate", key + "tax_rate").Value,
            LeadTimeDays = reader.ReadInt(item, "lead_time_days", key + "lead_time_days").Value,
        };
    }
}
