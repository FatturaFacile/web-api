// <copyright file="OrderConfirmationApprovalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The optional body of the approval of a supplier confirmation: apply_price and notes.
/// </summary>
public sealed class OrderConfirmationApprovalPayload
{
    private readonly JsonFieldReader _reader;
    private readonly bool _applyPrice;
    private readonly string? _notes;

    private OrderConfirmationApprovalPayload(JsonFieldReader reader, bool applyPrice, string? notes)
    {
        _reader = reader;
        _applyPrice = applyPrice;
        _notes = notes;
    }

    /// <summary>
    /// Reads the body (an absent or empty body has no fields).
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static OrderConfirmationApprovalPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var applyPrice = reader.ReadBoolean(body, "apply_price").Value ?? false;
        var notes = reader.ReadString(body, "notes").Value;
        return new OrderConfirmationApprovalPayload(reader, applyPrice, notes);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="confirmationId">The confirmation of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ApproveOrderConfirmationCommand> EnsureAsync(Guid id, Guid confirmationId, IValidator<ApproveOrderConfirmationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ApproveOrderConfirmationCommand(id, confirmationId, _applyPrice, _notes), validator, cancellationToken);
}
