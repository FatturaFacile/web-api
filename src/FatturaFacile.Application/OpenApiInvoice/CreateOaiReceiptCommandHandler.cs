// <copyright file="CreateOaiReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="CreateOaiReceiptCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOaiReceiptCommandHandler(OaiReceipts receipts, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOaiReceiptCommand, OaiReceiptResultDto>
{
    /// <inheritdoc/>
    public Task<OaiReceiptResultDto> Handle(CreateOaiReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiReceiptResultDto> HandleCoreAsync(CreateOaiReceiptCommand request, CancellationToken cancellationToken)
    {
        var kind = OaiReceiptKinds.FromSegment(request.Segment) ?? throw OaiErrors.ReceiptNotFound();
        var payload = OaiPayloadFields.ForReceipt(kind, request.Body);
        var target = await receipts.OpenAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.CreateReceipt(kind, payload), cancellationToken).ConfigureAwait(false);
        var answer = OaiReceipts.WithDefaults(reply.Record, OaiText.Read(payload, "fiscal_id"), remoteId: null);
        var (row, _) = await receipts.UpsertAsync(kind, answer, cancellationToken).ConfigureAwait(false);
        row.RequestPayloadJson = OaiRedactor.Redact(payload)?.ToJsonString();
        var window = OaiReceiptQueueWindow.Describe(clock.UtcNow);
        if (window.Active)
        {
            row.QueuedWindowNoticeAt = clock.UtcNow;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OaiReceiptResultDto(mapper.Map<OaiReceiptDto>(row), window);
    }
}
