// <copyright file="VoidOaiReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="VoidOaiReceiptCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class VoidOaiReceiptCommandHandler(OaiReceipts receipts, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<VoidOaiReceiptCommand, OaiReceiptResultDto>
{
    /// <inheritdoc/>
    public Task<OaiReceiptResultDto> Handle(VoidOaiReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiReceiptResultDto> HandleCoreAsync(VoidOaiReceiptCommand request, CancellationToken cancellationToken)
    {
        var row = await receipts.RequireAsync(request.Segment, request.Id, cancellationToken).ConfigureAwait(false);
        var remoteId = OaiReceipts.RemoteId(row);
        var target = await receipts.OpenAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.DeleteReceipt(row.Kind, remoteId), cancellationToken).ConfigureAwait(false);
        var answer = OaiReceipts.WithDefaults(reply.Record, row.FiscalId, remoteId);

        // A receipt answers a void with a single "items" object.
        if (answer["items"] is JsonObject item)
        {
            answer["items"] = new JsonArray(item.DeepClone());
        }

        // The void answer does not repeat the flags: a voided document cannot be voided again.
        answer["is_voidable"] ??= false;

        var result = await receipts.SaveChangeAsync(row, answer, cancellationToken).ConfigureAwait(false);
        return new OaiReceiptResultDto(mapper.Map<OaiReceiptDto>(result), OaiReceiptQueueWindow.Describe(clock.UtcNow));
    }
}
