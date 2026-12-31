// <copyright file="SimulateAdrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Simulates a load.</summary>
/// <param name="evaluator">The evaluator dependency.</param>
/// <param name="drivers">The drivers dependency.</param>
/// <param name="vehicles">The vehicles dependency.</param>
/// <param name="products">The products dependency.</param>
/// <param name="clock">The clock dependency.</param>
public sealed class SimulateAdrCommandHandler(
    AdrEvaluator evaluator,
    IRepository<AdrDriverCertificate> drivers,
    IRepository<AdrVehicleProfile> vehicles,
    IRepository<CatalogProduct> products,
    IDateTimeProvider clock)
    : IRequestHandler<SimulateAdrCommand, AdrEvaluationDto>
{
    /// <inheritdoc/>
    public Task<AdrEvaluationDto> Handle(SimulateAdrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrEvaluationDto> HandleCoreAsync(SimulateAdrCommand request, CancellationToken cancellationToken)
    {
        var ids = request.Items.Select(i => i.ProductId).Distinct().ToList();
        if (await products.CountAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false) != ids.Count)
        {
            throw RequestValidationException.ForField("items", "The selected product is invalid.");
        }

        var driver = request.DriverCertificateId is { } driverId
            ? await drivers.GetByIdAsync(driverId, cancellationToken).ConfigureAwait(false) ?? throw RequestValidationException.ForField("driver_certificate_id", "The selected driver certificate id is invalid.")
            : null;
        var vehicle = request.VehicleProfileId is { } vehicleId
            ? await vehicles.GetByIdAsync(vehicleId, cancellationToken).ConfigureAwait(false) ?? throw RequestValidationException.ForField("vehicle_profile_id", "The selected vehicle profile id is invalid.")
            : null;
        var date = request.Date ?? DateOnly.FromDateTime(clock.UtcNow);
        return await evaluator.EvaluateAsync(request.Items, driver, vehicle, date, request.Language, cancellationToken).ConfigureAwait(false);
    }
}
