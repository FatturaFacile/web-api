// <copyright file="DownloadEbillPayloadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="DownloadEbillPayloadCommand"/>.
/// </summary>
/// <param name="store">The transmissions.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DownloadEbillPayloadCommandHandler(
    EbillTransmissionStore store,
    EbillTransmissionLifecycle lifecycle,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DownloadEbillPayloadCommand, EbillPayloadFile>
{
    /// <inheritdoc />
    public Task<EbillPayloadFile> Handle(DownloadEbillPayloadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillPayloadFile> HandleCoreAsync(DownloadEbillPayloadCommand request, CancellationToken cancellationToken)
    {
        var transmission = await store.RequireAsync(request.TransmissionId, cancellationToken).ConfigureAwait(false);
        if (transmission.XmlPayload is not { } xml)
        {
            throw new EntityNotFoundException(EbillErrors.PayloadUnavailable, "No payload is stored for this eBill.", parameters: null);
        }

        var entry = transmission.Event(
            "payload_downloaded",
            EbillEventSources.User,
            clock.UtcNow,
            details: EbillDetails.Of(("xml_sha256", transmission.XmlSha256)));
        await lifecycle.AppendAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EbillPayloadFile($"ebill-{transmission.Id:D}.xml", xml, transmission.XmlSha256 ?? string.Empty);
    }
}
