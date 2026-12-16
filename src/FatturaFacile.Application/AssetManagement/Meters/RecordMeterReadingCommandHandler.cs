// <copyright file="RecordMeterReadingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>
/// Handles <see cref="RecordMeterReadingCommand"/> (Laravel "MaintenanceManagementService::recordMeterReading"): a reading cannot be lower
/// than the highest earlier reading of the same meter. The meter-based maintenance plans that become due belong to slice T1-103.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="user">The acting user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordMeterReadingCommandHandler(IRepository<ManagedAsset> assets, IRepository<AssetMeterReading> readings, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<RecordMeterReadingCommand, AssetMeterReadingDto>
{
    /// <inheritdoc/>
    public Task<AssetMeterReadingDto> Handle(RecordMeterReadingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetMeterReadingDto> HandleCoreAsync(RecordMeterReadingCommand request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var meter = request.MeterCode.Value!;
        var value = AssetFormat.Round2(request.ReadingValue.Value!.Value);
        var earlier = await readings.ListAsync(r => r.AssetId == request.Id && r.MeterCode == meter, cancellationToken).ConfigureAwait(false);
        if (earlier.Count > 0 && earlier.Max(r => r.ReadingValue) is var latest && value < latest)
        {
            throw AssetManagementErrors.MeterReadingBelowPrevious(meter, AssetFormat.Money(latest));
        }

        var reading = new AssetMeterReading
        {
            AssetId = request.Id,
            MeterCode = meter,
            ReadingValue = value,
            ReadAt = request.ReadAt.Value ?? clock.UtcNow,
            Source = "manual",
            RecordedByUserId = user.UserId,
            Notes = request.Notes.Value,
        };
        await readings.AddAsync(reading, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetMeterReadingDto>(reading);
    }
}
