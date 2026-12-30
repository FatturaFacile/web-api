// <copyright file="OaiStoreChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Sends a change of a store and mirrors the answer into the Italian configurations of the company.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OaiStoreChanges(OaiStore store, OaiGatewayClient gateway, IUnitOfWork unitOfWork)
{
    /// <summary>Applies a change.</summary>
    /// <param name="storeId">The store at the service.</param>
    /// <param name="call">The call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The store as the service describes it.</returns>
    public Task<JsonElement> ApplyAsync(string storeId, OaiGatewayRequest call, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(storeId);
        ArgumentNullException.ThrowIfNull(call);
        return ApplyCoreAsync(storeId, call, cancellationToken);
    }

    private async Task<JsonElement> ApplyCoreAsync(string storeId, OaiGatewayRequest call, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), call, cancellationToken).ConfigureAwait(false);
        var answer = reply.Record;
        foreach (var row in await store.ConfigurationsAsync(OaiCountries.Italy, cancellationToken).ConfigureAwait(false))
        {
            OaiStoreMirror.Apply(row, storeId, answer);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return JsonSerializer.SerializeToElement(answer);
    }
}
