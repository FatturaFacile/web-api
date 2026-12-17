// <copyright file="UpdateMpsBucketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Buckets;

/// <summary>Handles <see cref="UpdateMpsBucketCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="buckets">The buckets.</param>
/// <param name="logs">The audit trail.</param>
/// <param name="recalculator">The recalculation.</param>
/// <param name="lines">The released receipts.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class UpdateMpsBucketCommandHandler(
    MpsStore store,
    IRepository<MpsTimeBucket> buckets,
    IRepository<MpsOverrideLog> logs,
    MpsRecalculator recalculator,
    MpsLineWriter lines,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateMpsBucketCommand, MpsCellResultDto>
{
    /// <inheritdoc/>
    public Task<MpsCellResultDto> Handle(UpdateMpsBucketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<string> Govern(MpsTimeBucket bucket, UpdateMpsBucketCommand request)
    {
        var locking = string.Equals(request.Field, MpsVocabulary.FieldLock, StringComparison.Ordinal);

        // Locking is always allowed; every other edit, and unlocking a released bucket, is governed.
        if (locking && request.Locked)
        {
            return [];
        }

        var frozen = string.Equals(bucket.TimeFenceZone, MpsVocabulary.Frozen, StringComparison.Ordinal)
            || bucket.ReleasedAt is not null
            || (bucket.IsManuallyLocked && !locking);
        if (!frozen)
        {
            return string.Equals(bucket.TimeFenceZone, MpsVocabulary.Slushy, StringComparison.Ordinal) ? [MpsVocabulary.WarningSlushy] : [];
        }

        CheckOverride(request);
        return [MpsVocabulary.WarningOverride];
    }

    private static void CheckOverride(UpdateMpsBucketCommand request)
    {
        if (!request.ManagementOverride)
        {
            throw MpsErrors.FrozenBucket();
        }

        if (string.IsNullOrWhiteSpace(request.Note))
        {
            throw MpsErrors.NoteRequired();
        }
    }

    private async Task<MpsCellResultDto> HandleCoreAsync(UpdateMpsBucketCommand request, CancellationToken cancellationToken)
    {
        var bucket = await buckets.GetByIdAsync(request.BucketId, cancellationToken).ConfigureAwait(false) ?? throw MpsErrors.BucketNotFound();
        var schedule = await store.ScheduleAsync(bucket.ScheduleId, cancellationToken).ConfigureAwait(false);
        var horizon = await store.HorizonAsync(bucket.HorizonId, cancellationToken).ConfigureAwait(false);
        var warnings = Govern(bucket, request);
        var released = bucket.ReleasedAt is not null;
        decimal? before;
        var after = request.Value;
        switch (request.Field)
        {
            case MpsVocabulary.FieldReceipt:
                before = bucket.ConfirmedMpsReceiptQty;
                bucket.ConfirmedMpsReceiptQty = request.Value;
                bucket.ConfirmedIsManual = request.Value is not null;
                break;
            case MpsVocabulary.FieldForecast:
                before = bucket.ForecastDemandQty;
                bucket.ForecastDemandQty = request.Value ?? bucket.ForecastDemandQty;
                bucket.ForecastIsManual = request.Value is not null;
                break;
            default:
                before = bucket.IsManuallyLocked ? 1m : 0m;
                after = request.Locked ? 1m : 0m;
                bucket.IsManuallyLocked = request.Locked;
                bucket.IsFrozen = request.Locked || released || string.Equals(bucket.TimeFenceZone, MpsVocabulary.Frozen, StringComparison.Ordinal);
                break;
        }

        if (request.ManagementOverride && !string.IsNullOrWhiteSpace(request.Note))
        {
            bucket.OverrideReason = request.Note.Trim();
        }

        await logs.AddAsync(
            new MpsOverrideLog
            {
                BucketId = bucket.Id,
                ScheduleId = schedule.Id,
                Field = request.Field!,
                OldValue = before,
                NewValue = after,
                TimeFenceZone = bucket.TimeFenceZone,
                ManagementOverride = request.ManagementOverride,
                Reason = request.Note,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var summary = await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false);
        bucket = (await buckets.GetByIdAsync(request.BucketId, cancellationToken).ConfigureAwait(false))!;
        if (released && string.Equals(request.Field, MpsVocabulary.FieldReceipt, StringComparison.Ordinal))
        {
            await lines.ReplaceAsync(schedule, bucket, cancellationToken).ConfigureAwait(false);
        }

        return new(mapper.Map<MpsBucketDto>(bucket), warnings, summary);
    }
}
