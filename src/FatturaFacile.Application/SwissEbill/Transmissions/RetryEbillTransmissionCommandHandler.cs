// <copyright file="RetryEbillTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="RetryEbillTransmissionCommand"/>.
/// </summary>
/// <param name="store">The transmissions.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="delivery">The delivery.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetryEbillTransmissionCommandHandler(
    EbillTransmissionStore store,
    EbillTransmissionLifecycle lifecycle,
    EbillDelivery delivery,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RetryEbillTransmissionCommand, EbillTransmissionDto>
{
    /// <inheritdoc />
    public Task<EbillTransmissionDto> Handle(RetryEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillTransmissionDto> HandleCoreAsync(RetryEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        var transmission = await store.RequireAsync(request.TransmissionId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(transmission.Status, EbillTransmissionStatuses.FailedTechnical, StringComparison.Ordinal))
        {
            throw new ConflictException(EbillErrors.CannotRetry, "Only a transmission that failed technically can be retried.");
        }

        if (await store.HasActiveAsync(transmission.InvoiceId, transmission.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException(EbillErrors.AlreadyTransmitted, "This invoice already has an active eBill transmission.");
        }

        var previousError = transmission.ErrorCode;
        transmission.ResetForRetry();
        await lifecycle.TransitionAsync(
            transmission,
            EbillTransmissionStatuses.Queued,
            EbillEventSources.User,
            new EbillTransitionNote { Details = EbillDetails.Of(("previous_error", previousError)), EventType = "retry_requested" },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await delivery.DeliverAsync(transmission).ConfigureAwait(false);
        return EbillTransmissionPresenter.Present(transmission);
    }
}
