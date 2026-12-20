// <copyright file="SyncArubaNotificationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="SyncArubaNotificationsCommand"/>: an invoice that Aruba does not know has nothing to read, and is returned as it is.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="recorder">The notification recorder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncArubaNotificationsCommandHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    IArubaGateway gateway,
    ArubaNotificationRecorder recorder,
    ArubaTransmissionPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncArubaNotificationsCommand, ArubaTransmissionDto>
{
    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(SyncArubaNotificationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(SyncArubaNotificationsCommand request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, request.Direction, cancellationToken).ConfigureAwait(false);
        if (transmission.ArubaId is { } arubaId)
        {
            var files = await gateway.ListNotificationsAsync(arubaId, transmission.Direction, cancellationToken).ConfigureAwait(false);
            _ = await recorder.RecordAsync(transmission, files, cancellationToken).ConfigureAwait(false);
            transmissions.Update(transmission);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentDetailAsync(transmission, request.WithXml, cancellationToken).ConfigureAwait(false);
    }
}
