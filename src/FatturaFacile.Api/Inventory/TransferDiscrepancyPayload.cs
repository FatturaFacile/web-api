// <copyright file="TransferDiscrepancyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Transfers;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the bodies of the transfer discrepancy routes.
/// </summary>
public static class TransferDiscrepancyPayload
{
    private static readonly JsonElement EmptyObject = JsonElement.Parse("{}");

    /// <summary>
    /// Reads the body of a resolution.
    /// </summary>
    /// <param name="body">The JSON body, if the client sent one.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="discrepancyId">The discrepancy.</param>
    /// <param name="transferOrderId">The order of the route, if the route names one.</param>
    /// <returns>The command.</returns>
    public static ResolveTransferDiscrepancyCommand Resolve(JsonElement? body, JsonFieldReader reader, Guid discrepancyId, Guid? transferOrderId)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var source = body is { ValueKind: JsonValueKind.Object } sent ? sent : EmptyObject;
        return new ResolveTransferDiscrepancyCommand(discrepancyId, transferOrderId) { Resolution = reader.ReadString(source, "resolution") };
    }
}
