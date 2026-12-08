// <copyright file="SendEbillInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="SendEbillInvoiceCommand"/>.
/// </summary>
/// <param name="issuers">The issuers.</param>
/// <param name="transmitter">The transmitter.</param>
public sealed class SendEbillInvoiceCommandHandler(IRepository<EbillSetting> issuers, EbillTransmitter transmitter)
    : IRequestHandler<SendEbillInvoiceCommand, EbillTransmissionDto>
{
    /// <inheritdoc />
    public Task<EbillTransmissionDto> Handle(SendEbillInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillTransmissionDto> HandleCoreAsync(SendEbillInvoiceCommand request, CancellationToken cancellationToken)
    {
        EbillSetting? issuer = null;
        if (request.IssuerId is { } issuerId)
        {
            issuer = await issuers.GetByIdAsync(issuerId, cancellationToken).ConfigureAwait(false);
            if (issuer is not { IsDeleted: false })
            {
                throw RequestValidationException.ForField("issuer_id", "The selected issuer id is invalid.");
            }
        }

        var transmission = await transmitter.SendAsync(request.InvoiceId, issuer, supersedes: null, cancellationToken).ConfigureAwait(false);
        return EbillTransmissionPresenter.Present(transmission);
    }
}
