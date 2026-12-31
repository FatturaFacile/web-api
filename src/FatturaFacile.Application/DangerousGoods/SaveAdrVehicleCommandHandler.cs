// <copyright file="SaveAdrVehicleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Saves a vehicle profile.</summary>
/// <param name="vehicles">The vehicles dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class SaveAdrVehicleCommandHandler(
    IRepository<AdrVehicleProfile> vehicles,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveAdrVehicleCommand, AdrVehicleProfileDto>
{
    /// <inheritdoc/>
    public Task<AdrVehicleProfileDto> Handle(SaveAdrVehicleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrVehicleProfileDto> HandleCoreAsync(SaveAdrVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = request.Id is { } id
            ? await vehicles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_vehicle_not_found")
            : new AdrVehicleProfile();
        vehicle.FleetVehicleId = request.FleetVehicleId.Or(vehicle.FleetVehicleId);
        vehicle.LicensePlate = request.LicensePlate.Or(vehicle.LicensePlate) ?? vehicle.LicensePlate;
        vehicle.HasOrangePlates = request.HasOrangePlates.Or(vehicle.HasOrangePlates) ?? vehicle.HasOrangePlates;
        vehicle.HasAdrEquipmentKit = request.HasAdrEquipmentKit.Or(vehicle.HasAdrEquipmentKit) ?? vehicle.HasAdrEquipmentKit;
        vehicle.AdrVehicleCertificateExpiry = request.AdrVehicleCertificateExpiry.Or(vehicle.AdrVehicleCertificateExpiry);
        vehicle.TunnelPermitCategory = request.TunnelPermitCategory.Or(vehicle.TunnelPermitCategory);
        var (vehicleId, plate) = (vehicle.Id, vehicle.LicensePlate);
        if (await vehicles.AnyAsync(v => v.LicensePlate == plate && v.Id != vehicleId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("license_plate", "The license plate has already been taken.");
        }

        if (request.Id is null)
        {
            await vehicles.AddAsync(vehicle, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AdrVehicleProfileDto>(vehicle);
    }
}
