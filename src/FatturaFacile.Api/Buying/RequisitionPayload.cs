// <copyright file="RequisitionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Buying;

/// <summary>
/// Reads a requisition request body, in the vocabulary of the v1 routes (quantity, unit_of_measure,
/// requested_delivery_date) or of the legacy "procurement/requisitions" routes (quantity_requested, uom,
/// required_by_date), keeping the JSON type mistakes for the validation step.
/// </summary>
public sealed class RequisitionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveRequisitionCommand _template;

    private RequisitionPayload(JsonFieldReader reader, SaveRequisitionCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Parses a request body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="legacy">Whether the legacy vocabulary applies.</param>
    /// <returns>The parsed payload.</returns>
    public static RequisitionPayload Parse(JsonElement body, bool legacy)
    {
        var reader = new JsonFieldReader();
        var template = new SaveRequisitionCommand(Legacy: legacy)
        {
            Title = reader.ReadString(body, "title"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Urgency = reader.ReadString(body, "urgency"),
            RequestedDeliveryDate = reader.ReadDateOnly(body, legacy ? "required_by_date" : "requested_delivery_date"),
            EconomicJustification = reader.ReadString(body, "economic_justification"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
            Lines = ReadLines(reader, body, legacy),
        };
        return new RequisitionPayload(reader, template);
    }

    /// <summary>
    /// Reads the lines of a body (shared with the budget preview).
    /// </summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="legacy">Whether the legacy vocabulary applies.</param>
    /// <returns>The optional line inputs.</returns>
    public static Optional<IReadOnlyList<RequisitionLineInput>?> ReadLines(JsonFieldReader reader, JsonElement body, bool legacy)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index, legacy));
    }

    /// <summary>
    /// Builds the save command and validates the types read.
    /// </summary>
    /// <param name="id">The requisition identifier, <see langword="null"/> on creation.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveRequisitionCommand> EnsureTypesAsync(Guid? id, IValidator<SaveRequisitionCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);

    private static RequisitionLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index, bool legacy)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        var quantityName = legacy ? "quantity_requested" : "quantity";
        var unitName = legacy ? "uom" : "unit_of_measure";
        return new RequisitionLineInput(
            reader.ReadString(line, "item_type", key + ".item_type").Value,
            reader.ReadGuid(line, "catalog_item_id", key + ".catalog_item_id").Value,
            reader.ReadGuid(line, "supplier_catalog_id", key + ".supplier_catalog_id").Value,
            reader.ReadGuid(line, "suggested_supplier_id", key + ".suggested_supplier_id").Value,
            reader.ReadString(line, "description", key + ".description").Value,
            reader.ReadDecimal(line, quantityName, key + "." + quantityName).Value,
            reader.ReadString(line, unitName, key + "." + unitName).Value,
            reader.ReadDecimal(line, "estimated_unit_price", key + ".estimated_unit_price").Value,
            reader.ReadGuid(line, "cost_center_id", key + ".cost_center_id").Value,
            reader.ReadGuid(line, "project_id", key + ".project_id").Value);
    }
}
