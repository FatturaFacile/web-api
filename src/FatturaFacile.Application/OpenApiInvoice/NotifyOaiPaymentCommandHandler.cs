// <copyright file="NotifyOaiPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="NotifyOaiPaymentCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="reports">The reports.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NotifyOaiPaymentCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiEreports reports, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<NotifyOaiPaymentCommand, OaiEreportDto>
{
    /// <inheritdoc/>
    public Task<OaiEreportDto> Handle(NotifyOaiPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiEreportDto> HandleCoreAsync(NotifyOaiPaymentCommand request, CancellationToken cancellationToken)
    {
        var payload = new JsonObject();
        if (!string.IsNullOrWhiteSpace(request.InvoiceId))
        {
            payload["invoice_id"] = request.InvoiceId;
        }

        if (!string.IsNullOrWhiteSpace(request.DocumentNumber))
        {
            payload["document_number"] = request.DocumentNumber;
        }

        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var call = OaiGatewayRequest.CreatePaymentNotification(payload);
        var reply = await gateway.SendAsync(gateway.Open(setting), call, cancellationToken).ConfigureAwait(false);
        var answer = reply.Record;
        if (!answer.ContainsKey("document_id"))
        {
            answer["document_id"] = (payload["document_number"] ?? payload["invoice_id"])?.DeepClone();
        }

        var row = await reports.FindOrAddAsync(OaiEreportKinds.PaymentNotification, OaiText.Read(answer, "id"), cancellationToken).ConfigureAwait(false);
        OaiEreports.Apply(row, answer, clock.UtcNow);
        row.RequestPayloadJson = OaiRedactor.Redact(payload)?.ToJsonString();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiEreportDto>(row);
    }
}
