// <copyright file="PurchaseOrderDecisionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The optional body of an approve or reject request: reason, notes and delegate_to_user_id.
/// </summary>
public sealed class PurchaseOrderDecisionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PurchaseOrderDecisionInput _input;

    private PurchaseOrderDecisionPayload(JsonFieldReader reader, PurchaseOrderDecisionInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body (an absent or empty body has no fields).
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchaseOrderDecisionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new PurchaseOrderDecisionInput
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            DelegateToUserId = reader.ReadGuid(body, "delegate_to_user_id"),
        };
        return new PurchaseOrderDecisionPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="approve"><see langword="true"/> to approve, <see langword="false"/> to reject.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DecideProcurementOrderCommand> EnsureAsync(Guid id, bool approve, IValidator<DecideProcurementOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new DecideProcurementOrderCommand(id, approve, _input), validator, cancellationToken);
}
