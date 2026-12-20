// <copyright file="SimulateArubaNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="SimulateArubaNotificationCommand"/>: the notification is published at Aruba, so that a later read finds it, and
/// stored as if the webhook had delivered it, which moves the state of an issued invoice.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="simulator">The hooks of the in-process Aruba service.</param>
/// <param name="recorder">The notification recorder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a simulation.")]
public sealed class SimulateArubaNotificationCommandHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    IRepository<ArubaNotification> notifications,
    IArubaSimulator simulator,
    ArubaNotificationRecorder recorder,
    ArubaTransmissionPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SimulateArubaNotificationCommand, ArubaTransmissionDto>
{
    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(SimulateArubaNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(SimulateArubaNotificationCommand request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.TransmissionId!.Value, direction: null, cancellationToken).ConfigureAwait(false);
        var id = transmission.Id;
        var type = request.NotificationType!;
        var sequence = (await notifications.ListAsync(n => n.ArubaTransmissionId == id && n.NotifyType == type, cancellationToken).ConfigureAwait(false)).Count + 1;
        var file = ArubaSimulatedNotifications.Build(transmission, type, sequence, clock.UtcNow);
        if (transmission.ArubaId is { } arubaId)
        {
            simulator.PublishNotification(transmission.Direction, arubaId, file);
        }

        _ = await recorder.RecordAsync(transmission, [file], cancellationToken).ConfigureAwait(false);
        transmissions.Update(transmission);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(transmission, cancellationToken).ConfigureAwait(false);
    }
}
