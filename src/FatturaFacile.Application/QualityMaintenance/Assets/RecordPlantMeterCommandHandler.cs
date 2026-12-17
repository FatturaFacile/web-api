// <copyright file="RecordPlantMeterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="RecordPlantMeterCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordPlantMeterCommandHandler(PlantAssetBook book, IRepository<AssetMeterReading> readings, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordPlantMeterCommand, PlantAssetDto>
{
    /// <inheritdoc/>
    public Task<PlantAssetDto> Handle(RecordPlantMeterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlantAssetDto> HandleCoreAsync(RecordPlantMeterCommand request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        var (profile, isNew) = await book.ProfileAsync(asset.Id, cancellationToken).ConfigureAwait(false);
        if (request.OperatingHours.Value is { } hours)
        {
            if (hours < profile.OperatingHours)
            {
                throw QmcErrors.MeterLower("operating_hours", AssetFormat.Money(profile.OperatingHours));
            }

            await AddReadingAsync(request, profile.HoursMeterCode, hours, cancellationToken).ConfigureAwait(false);
            profile.OperatingHours = hours;
        }

        if (request.CycleCount.Value is { } cycles)
        {
            if (cycles < profile.CycleCount)
            {
                throw QmcErrors.MeterLower("cycle_count", profile.CycleCount.ToString(CultureInfo.InvariantCulture));
            }

            await AddReadingAsync(request, QmcPlantVocabulary.CyclesMeterCode, cycles, cancellationToken).ConfigureAwait(false);
            profile.CycleCount = cycles;
        }

        await book.StoreAsync(profile, isNew, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }

    private async Task AddReadingAsync(RecordPlantMeterCommand request, string meter, decimal value, CancellationToken cancellationToken)
    {
        var assetId = request.AssetId;
        var earlier = await readings.ListAsync(x => x.AssetId == assetId && x.MeterCode == meter, cancellationToken).ConfigureAwait(false);
        if (earlier.Count > 0 && earlier.Max(x => x.ReadingValue) is var latest && value < latest)
        {
            throw AssetManagementErrors.MeterReadingBelowPrevious(meter, AssetFormat.Money(latest));
        }

        var reading = new AssetMeterReading
        {
            AssetId = assetId,
            MeterCode = meter,
            ReadingValue = AssetFormat.Round2(value),
            ReadAt = request.ReadAt.Value ?? clock.UtcNow,
            Source = "manual",
            RecordedByUserId = user.UserId,
            Notes = request.Notes.Value,
        };
        await readings.AddAsync(reading, cancellationToken).ConfigureAwait(false);
    }
}
