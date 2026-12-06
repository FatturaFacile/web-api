// <copyright file="CallOffPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a blanket agreement call-off request body.
/// </summary>
public sealed class CallOffPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CallOffBlanketAgreementCommand _template;

    private CallOffPayload(JsonFieldReader reader, CallOffBlanketAgreementCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CallOffPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new CallOffBlanketAgreementCommand(Guid.Empty)
        {
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
            RequestedDeliveryDate = reader.ReadDateOnly(body, "requested_delivery_date"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new CallOffPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The agreement to release against.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CallOffBlanketAgreementCommand> EnsureTypesAsync(Guid id, IValidator<CallOffBlanketAgreementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);

    private static CallOffLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        return new CallOffLineInput(
            reader.ReadGuid(line, "blanket_agreement_line_id", key + ".blanket_agreement_line_id").Value,
            reader.ReadDecimal(line, "quantity", key + ".quantity").Value,
            reader.ReadDecimal(line, "amount", key + ".amount").Value);
    }
}
