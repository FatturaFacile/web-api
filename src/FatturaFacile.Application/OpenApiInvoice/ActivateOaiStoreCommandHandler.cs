// <copyright file="ActivateOaiStoreCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ActivateOaiStoreCommand"/>.</summary>
/// <param name="changes">The store changes.</param>
public sealed class ActivateOaiStoreCommandHandler(OaiStoreChanges changes)
    : IRequestHandler<ActivateOaiStoreCommand, JsonElement>
{
    /// <inheritdoc/>
    public Task<JsonElement> Handle(ActivateOaiStoreCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<JsonElement> HandleCoreAsync(ActivateOaiStoreCommand request, CancellationToken cancellationToken)
    {
        var body = new JsonObject { ["active"] = 1 };
        if (request.Years is { } years)
        {
            body["years"] = years;
        }

        var call = OaiGatewayRequest.ActivateStore(request.StoreId, body);
        return changes.ApplyAsync(request.StoreId, call, cancellationToken);
    }
}
