// <copyright file="CmmsMeterRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>
/// Stores the readings of the asset counters. A reading with an already known external reference is a retry and changes nothing.
/// </summary>
/// <param name="book">The asset book.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="details">The CMMS details.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="plans">The maintenance plan evaluator.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsMeterRecorder(
    CmmsAssetBook book,
    IRepository<AssetMeterReading> readings,
    IRepository<QmcPlantAssetProfile> profiles,
    IRepository<CmmsAssetDetail> details,
    ICurrentUserService user,
    IDateTimeProvider clock,
    CmmsPlanEvaluator plans,
    IUnitOfWork unitOfWork)
{
    private const int ToleranceMinutes = 5;

    /// <summary>Records a reading and saves it.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="message">The reading, already validated.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The stored reading.</returns>
    public Task<AssetMeterReading> RecordAsync(Guid assetId, TelemetryMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RecordCoreAsync(assetId, message, cancellationToken);
    }

    private async Task<AssetMeterReading> RecordCoreAsync(Guid assetId, TelemetryMessage message, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var at = message.RecordedAt ?? now;
        if (at > now.AddMinutes(ToleranceMinutes))
        {
            throw CmmsErrors.ReadingInFuture();
        }

        var reference = string.IsNullOrEmpty(message.ExternalRef) ? null : message.ExternalRef;
        if (reference is not null)
        {
            var known = await readings.ListAsync(x => x.AssetId == assetId && x.ExternalReference == reference, cancellationToken).ConfigureAwait(false);
            if (known.Count > 0)
            {
                return known[0];
            }
        }

        var (detail, newDetail) = await book.DetailAsync(assetId, cancellationToken).ConfigureAwait(false);
        var (profile, newProfile) = await book.ProfileAsync(assetId, cancellationToken).ConfigureAwait(false);
        var meter = detail.MeterType ?? CmmsVocabulary.CustomMeter;
        var code = CmmsVocabulary.MeterCode(meter, profile.HoursMeterCode);
        var value = AssetFormat.Round2(message.ReadingValue!.Value);
        var previous = await book.LatestReadingAsync(assetId, code, at, cancellationToken).ConfigureAwait(false);
        if (previous is not null && value < previous.ReadingValue)
        {
            throw CmmsErrors.ReadingDecreasing();
        }

        var latest = await book.LatestReadingAsync(assetId, code, DateTime.MaxValue, cancellationToken).ConfigureAwait(false);
        var reading = new AssetMeterReading
        {
            AssetId = assetId,
            MeterCode = code,
            ReadingValue = value,
            Delta = Math.Max(0m, value - ((previous ?? latest)?.ReadingValue ?? 0m)),
            ReadAt = at,
            Source = message.Source ?? CmmsVocabulary.ManualSource,
            RecordedByUserId = user.UserId,
            ExternalReference = reference,
            Notes = message.Notes,
        };
        await readings.AddAsync(reading, cancellationToken).ConfigureAwait(false);

        if (detail.MeterType is null)
        {
            detail.MeterType = meter;
            if (newDetail)
            {
                await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                details.Update(detail);
            }
        }

        // The plant profile of the quality and maintenance module keeps the running counters too.
        if (latest is null || at >= latest.ReadAt)
        {
            await UpdateCountersAsync(profile, newProfile, meter, value, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await plans.EvaluateAsync(assetId, cancellationToken).ConfigureAwait(false);
        return reading;
    }

    private async Task UpdateCountersAsync(QmcPlantAssetProfile profile, bool isNew, string meter, decimal value, CancellationToken cancellationToken)
    {
        if (string.Equals(meter, CmmsVocabulary.OperatingHoursMeter, StringComparison.Ordinal))
        {
            profile.OperatingHours = value;
        }
        else if (string.Equals(meter, CmmsVocabulary.CyclesMeter, StringComparison.Ordinal))
        {
            profile.CycleCount = (long)value;
        }
        else
        {
            return;
        }

        if (isNew)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }
    }
}
