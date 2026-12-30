// <copyright file="ReturnOaiReceiptItemsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ReturnOaiReceiptItemsCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReturnOaiReceiptItemsCommandHandler(OaiReceipts receipts, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<ReturnOaiReceiptItemsCommand, OaiReceiptResultDto>
{
    /// <inheritdoc/>
    public Task<OaiReceiptResultDto> Handle(ReturnOaiReceiptItemsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiReceiptResultDto> HandleCoreAsync(ReturnOaiReceiptItemsCommand request, CancellationToken cancellationToken)
    {
        var sale = await receipts.RequireAsync(request.Segment, request.Id, cancellationToken).ConfigureAwait(false);
        var remoteId = OaiReceipts.RemoteId(sale);
        var payload = OaiPayloadFields.ForReturn(sale.Kind, request.Body);
        var target = await receipts.OpenAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.UpdateReceipt(sale.Kind, remoteId, payload), cancellationToken).ConfigureAwait(false);
        var answer = OaiReceipts.WithDefaults(reply.Record, sale.FiscalId, remoteId: null);
        var result = await receipts.SaveChangeAsync(sale, answer, cancellationToken).ConfigureAwait(false);
        return new OaiReceiptResultDto(mapper.Map<OaiReceiptDto>(result), OaiReceiptQueueWindow.Describe(clock.UtcNow));
    }
}
