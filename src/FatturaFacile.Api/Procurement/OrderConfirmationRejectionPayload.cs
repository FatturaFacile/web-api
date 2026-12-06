// <copyright file="OrderConfirmationRejectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the rejection of a supplier confirmation: the reason.
/// </summary>
public sealed class OrderConfirmationRejectionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _reason;

    private OrderConfirmationRejectionPayload(JsonFieldReader reader, string? reason)
    {
        _reader = reader;
        _reason = reason;
    }

    /// <summary>
    /// Reads the body (an absent or empty body has no fields).
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static OrderConfirmationRejectionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new OrderConfirmationRejectionPayload(reader, reader.ReadString(body, "reason").Value);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="confirmationId">The confirmation of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RejectOrderConfirmationCommand> EnsureAsync(Guid id, Guid confirmationId, IValidator<RejectOrderConfirmationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RejectOrderConfirmationCommand(id, confirmationId, _reason), validator, cancellationToken);
}
