// <copyright file="RequisitionConvertPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Buying.Requisitions;
using FluentValidation;

namespace FatturaFacile.Api.Buying;

/// <summary>
/// Reads the body of a requisition conversion ("target_type", "supplier_id", "supplier_ids", "title", "submission_deadline",
/// "expected_delivery_date", "notes", "consolidate_matching_items" and the "items" with "requisition_line_id" and "quantity"),
/// keeping the JSON type mistakes for the validation step.
/// </summary>
public static class RequisitionConvertPayload
{
    /// <summary>
    /// Parses and validates a conversion body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ConvertRequisitionsCommand> ParseAsync(JsonElement body, IValidator<ConvertRequisitionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "items").Select((item, index) =>
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            return new ConversionItem(
                reader.ReadGuid(item, "requisition_line_id", key + ".requisition_line_id").Value ?? Guid.Empty,
                reader.ReadDecimal(item, "quantity", key + ".quantity").Value);
        });
        var command = new ConvertRequisitionsCommand
        {
            TargetType = reader.ReadString(body, "target_type").Value,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            SupplierIds = reader.ReadStringList(body, "supplier_ids").Value?.Select(ParseId).ToList(),
            Title = reader.ReadString(body, "title").Value,
            SubmissionDeadline = reader.ReadDate(body, "submission_deadline").Value,
            ExpectedDeliveryDate = reader.ReadDate(body, "expected_delivery_date").Value is { } day ? DateOnly.FromDateTime(day) : null,
            Notes = reader.ReadString(body, "notes").Value,
            ConsolidateMatchingItems = reader.ReadBoolean(body, "consolidate_matching_items").Value ?? false,
            Items = items.Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Guid ParseId(string value) => Guid.TryParse(value, out var id) ? id : Guid.Empty;
}
