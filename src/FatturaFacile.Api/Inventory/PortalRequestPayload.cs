// <copyright file="PortalRequestPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Portal;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the customer movement request endpoints.
/// </summary>
public static class PortalRequestPayload
{
    /// <summary>
    /// Reads the body that approves a request.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The request.</param>
    /// <returns>The command.</returns>
    public static ApprovePortalMovementRequestCommand Approve(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ApprovePortalMovementRequestCommand(id) { DecisionNote = reader.ReadString(body, "decision_note") };
    }

    /// <summary>
    /// Reads the body that rejects a request.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The request.</param>
    /// <returns>The command.</returns>
    public static RejectPortalMovementRequestCommand Reject(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RejectPortalMovementRequestCommand(id) { DecisionNote = reader.ReadString(body, "decision_note") };
    }
}
