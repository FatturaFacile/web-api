// <copyright file="AssignAdrTransportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Assigns the transport.</summary>
/// <param name="service">The service dependency.</param>
/// <param name="drivers">The drivers dependency.</param>
/// <param name="vehicles">The vehicles dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class AssignAdrTransportCommandHandler(
    DeliveryNoteAdrService service,
    IRepository<AdrDriverCertificate> drivers,
    IRepository<AdrVehicleProfile> vehicles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignAdrTransportCommand, AdrEvaluationDto>
{
    /// <inheritdoc/>
    public Task<AdrEvaluationDto> Handle(AssignAdrTransportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrEvaluationDto> HandleCoreAsync(AssignAdrTransportCommand request, CancellationToken cancellationToken)
    {
        var note = await service.FindAsync(request.DeliveryNoteId, cancellationToken).ConfigureAwait(false);
        if (request.DriverCertificateId is { } driverId && !await drivers.AnyAsync(d => d.Id == driverId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("driver_certificate_id", "The selected driver certificate id is invalid.");
        }

        if (request.VehicleProfileId is { } vehicleId && !await vehicles.AnyAsync(v => v.Id == vehicleId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("vehicle_profile_id", "The selected vehicle profile id is invalid.");
        }

        var summary = await service.FindSummaryAsync(note.Id, cancellationToken).ConfigureAwait(false) ?? new DeliveryNoteAdrSummary { DeliveryNoteId = note.Id };
        summary.DriverCertificateId = request.DriverCertificateId;
        summary.VehicleProfileId = request.VehicleProfileId;
        var result = await service.EvaluateAsync(note, summary, language: null, cancellationToken).ConfigureAwait(false);
        await service.RecordAsync(note.Id, summary, result, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
