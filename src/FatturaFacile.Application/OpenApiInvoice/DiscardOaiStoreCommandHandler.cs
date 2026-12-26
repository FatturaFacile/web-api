// <copyright file="DiscardOaiStoreCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="DiscardOaiStoreCommand"/>.</summary>
/// <param name="changes">The store changes.</param>
public sealed class DiscardOaiStoreCommandHandler(OaiStoreChanges changes)
    : IRequestHandler<DiscardOaiStoreCommand, JsonElement>
{
    /// <inheritdoc/>
    public Task<JsonElement> Handle(DiscardOaiStoreCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<JsonElement> HandleCoreAsync(DiscardOaiStoreCommand request, CancellationToken cancellationToken)
    {
        var body = new JsonObject();
        if (!string.IsNullOrEmpty(request.Reason))
        {
            body["reason"] = request.Reason;
        }

        var call = OaiGatewayRequest.DiscardStore(request.StoreId, body);
        return changes.ApplyAsync(request.StoreId, call, cancellationToken);
    }
}
