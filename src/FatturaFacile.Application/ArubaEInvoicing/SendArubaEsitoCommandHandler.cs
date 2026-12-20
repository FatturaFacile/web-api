// <copyright file="SendArubaEsitoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="SendArubaEsitoCommand"/>: the invoice must be a received one that the SDI identified, and it can be answered
/// once unless the SDI or Aruba refused the first answer.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="esiti">The answers of the buyer.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendArubaEsitoCommandHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaEsitoCommittente> esiti,
    IArubaGateway gateway,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendArubaEsitoCommand, ArubaEsitoDto>
{
    /// <inheritdoc/>
    public Task<ArubaEsitoDto> Handle(SendArubaEsitoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaEsitoDto> HandleCoreAsync(SendArubaEsitoCommand request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, ArubaDirections.In, cancellationToken).ConfigureAwait(false);
        var sdiId = transmission.SdiId;
        if (string.IsNullOrEmpty(sdiId))
        {
            throw ArubaErrors.EsitoNotSendable();
        }

        var transmissionId = transmission.Id;
        var previous = await esiti.ListAsync(e => e.ArubaTransmissionId == transmissionId, cancellationToken).ConfigureAwait(false);
        if (previous.Any(e => !string.Equals(e.Status, ArubaEsitoStatuses.Error, StringComparison.Ordinal)))
        {
            throw ArubaErrors.EsitoAlreadySent();
        }

        var description = string.Equals(request.Esito, ArubaEsitoCodes.Refused, StringComparison.Ordinal) ? request.Description!.Trim() : request.Description?.Trim();
        const int position = 1;
        var receipt = await gateway
            .SubmitEsitoAsync(new ArubaEsitoRequest(sdiId, transmission.Filename, request.Esito!, description, transmission.InvoiceNumber, transmission.InvoiceDate?.Year, position), cancellationToken)
            .ConfigureAwait(false);
        var now = clock.UtcNow;
        var esito = new ArubaEsitoCommittente
        {
            ArubaTransmissionId = transmissionId,
            Filename = transmission.Filename,
            SdiId = sdiId,
            Esito = request.Esito!,
            Numero = transmission.InvoiceNumber,
            Anno = transmission.InvoiceDate?.Year,
            Posizione = position,
            Description = description,
            MessageId = receipt.MessageId,
            EsitoFilename = receipt.EsitoFilename,
            Status = ArubaEsitoStatuses.Submitted,
            SubmittedAt = now,
            LastCheckedAt = now,
        };
        await esiti.AddAsync(esito, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ArubaEsitoDto>(esito);
    }
}
