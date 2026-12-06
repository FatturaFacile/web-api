// <copyright file="PurchaseOrderDispatchPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a dispatch request: channel and recipient.
/// </summary>
public sealed class PurchaseOrderDispatchPayload
{
    private readonly JsonFieldReader _reader;
    private readonly DispatchOrderInput _input;

    private PurchaseOrderDispatchPayload(JsonFieldReader reader, DispatchOrderInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchaseOrderDispatchPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new DispatchOrderInput
        {
            Channel = reader.ReadString(body, "channel").Value,
            Recipient = reader.ReadString(body, "recipient").Value,
        };
        return new PurchaseOrderDispatchPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DispatchProcurementOrderCommand> EnsureAsync(Guid id, IValidator<DispatchProcurementOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new DispatchProcurementOrderCommand(id, _input), validator, cancellationToken);
}
