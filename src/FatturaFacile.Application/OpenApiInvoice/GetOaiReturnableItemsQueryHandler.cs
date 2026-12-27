// <copyright file="GetOaiReturnableItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.OpenApiInvoice;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiReturnableItemsQuery"/>. The list is read from the service on every call.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="gateway">The client.</param>
public sealed class GetOaiReturnableItemsQueryHandler(OaiReceipts receipts, OaiGatewayClient gateway)
    : IRequestHandler<GetOaiReturnableItemsQuery, IReadOnlyList<JsonElement>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<JsonElement>> Handle(GetOaiReturnableItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<JsonElement>> HandleCoreAsync(GetOaiReturnableItemsQuery request, CancellationToken cancellationToken)
    {
        var row = await receipts.RequireAsync(request.Segment, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Kind, OaiReceiptKinds.EReceipt, StringComparison.Ordinal))
        {
            throw OaiErrors.ReturnableItemsOnlyForEReceipts();
        }

        var remoteId = OaiReceipts.RemoteId(row);
        var target = await receipts.OpenAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.ReturnableItems(remoteId), cancellationToken).ConfigureAwait(false);
        return [.. reply.Records().Select(r => JsonSerializer.SerializeToElement(r))];
    }
}
