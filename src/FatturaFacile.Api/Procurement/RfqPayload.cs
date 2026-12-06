// <copyright file="RfqPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the JSON bodies that create or change a request for quotation.
/// </summary>
public static class RfqPayload
{
    /// <summary>
    /// Reads the body of "POST rfqs".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRfqCommand> ParseCreateAsync(JsonElement body, IValidator<CreateRfqCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRfqCommand
        {
            Title = reader.ReadString(body, "title").Value,
            Description = reader.ReadString(body, "description").Value,
            Currency = reader.ReadString(body, "currency_code").Value ?? reader.ReadString(body, "currency").Value,
            Incoterms = reader.ReadString(body, "incoterms").Value,
            SubmissionDeadline = reader.ReadDate(body, "submission_deadline").Value,
            ResponseDeadline = reader.ReadDateOnly(body, "response_deadline").Value,
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date").Value,
            EvaluationWeights = RfqPayloadReader.Weights(reader, body, withPayment: true),
            SealedBidding = reader.ReadBoolean(body, "sealed_bidding").Value ?? false,
            PurchaseRequisitionId = reader.ReadGuid(body, "purchase_requisition_id").Value,
            CostCenterId = reader.ReadGuid(body, "cost_center_id").Value,
            Notes = reader.ReadString(body, "notes").Value,
            SupplierIds = RfqPayloadReader.Guids(reader, body, "supplier_ids") ?? [],
            Lines = RfqPayloadReader.Lines(reader, body, withRequiredBy: true) ?? [],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of "POST rfqs/from-requisitions".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRfqFromRequisitionsCommand> ParseFromRequisitionsAsync(JsonElement body, IValidator<CreateRfqFromRequisitionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRfqFromRequisitionsCommand
        {
            PurchaseRequisitionIds = RfqPayloadReader.Guids(reader, body, "purchase_requisition_ids") ?? [],
            LineIds = RfqPayloadReader.Guids(reader, body, "line_ids"),
            Title = reader.ReadString(body, "title").Value,
            Description = reader.ReadString(body, "description").Value,
            Currency = reader.ReadString(body, "currency_code").Value,
            Incoterms = reader.ReadString(body, "incoterms").Value,
            SubmissionDeadline = reader.ReadDate(body, "submission_deadline").Value,
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date").Value,
            EvaluationWeights = RfqPayloadReader.Weights(reader, body, withPayment: false),
            SealedBidding = reader.ReadBoolean(body, "sealed_bidding").Value ?? false,
            ConsolidateMatchingItems = reader.ReadBoolean(body, "consolidate_matching_items").Value ?? false,
            SupplierIds = RfqPayloadReader.Guids(reader, body, "supplier_ids") ?? [],
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of "PUT rfqs/{rfq}": only the fields that are present change.
    /// </summary>
    /// <param name="id">The RFQ.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRfqCommand> ParseUpdateAsync(Guid id, JsonElement body, IValidator<UpdateRfqCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var currency = reader.ReadString(body, "currency_code");
        var command = new UpdateRfqCommand(id)
        {
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description").Value,
            Currency = currency.HasValue ? currency : reader.ReadString(body, "currency"),
            Incoterms = reader.ReadString(body, "incoterms").Value,
            SubmissionDeadline = reader.ReadDate(body, "submission_deadline"),
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date").Value,
            EvaluationWeights = RfqPayloadReader.Weights(reader, body, withPayment: true),
            SealedBidding = reader.ReadBoolean(body, "sealed_bidding").Value,
            CostCenterId = reader.ReadGuid(body, "cost_center_id").Value,
            Notes = reader.ReadString(body, "notes").Value,
            SupplierIds = RfqPayloadReader.Guids(reader, body, "supplier_ids"),
            Lines = RfqPayloadReader.Lines(reader, body, withRequiredBy: false),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
