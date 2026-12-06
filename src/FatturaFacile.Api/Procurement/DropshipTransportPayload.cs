// <copyright file="DropshipTransportPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the request that issues the custom transport document of a dropshipment: carrier, tracking_number, packages,
/// gross_weight, transport_by and shipment_date.
/// </summary>
public sealed class DropshipTransportPayload
{
    private readonly JsonFieldReader _reader;
    private readonly DropshipTransportInput _input;

    private DropshipTransportPayload(JsonFieldReader reader, DropshipTransportInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static DropshipTransportPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new DropshipTransportInput
        {
            Carrier = reader.ReadString(body, "carrier").Value,
            TrackingNumber = reader.ReadString(body, "tracking_number").Value,
            Packages = reader.ReadInt(body, "packages").Value,
            GrossWeight = reader.ReadDecimal(body, "gross_weight").Value,
            TransportBy = reader.ReadString(body, "transport_by").Value,
            ShipmentDate = reader.ReadDateOnly(body, "shipment_date").Value,
        };
        return new DropshipTransportPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The dropshipment of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<IssueDropshipmentDdtCommand> EnsureAsync(Guid id, IValidator<IssueDropshipmentDdtCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new IssueDropshipmentDdtCommand(id, _input), validator, cancellationToken);
}
