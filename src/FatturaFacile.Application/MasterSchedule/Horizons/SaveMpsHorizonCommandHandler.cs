// <copyright file="SaveMpsHorizonCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Horizons;

/// <summary>Handles <see cref="SaveMpsHorizonCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="horizons">The horizons.</param>
/// <param name="recalculator">The recalculation.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveMpsHorizonCommandHandler(MpsStore store, IRepository<MpsPlanningHorizon> horizons, MpsRecalculator recalculator, IMapper mapper)
    : IRequestHandler<SaveMpsHorizonCommand, MpsHorizonDto>
{
    /// <inheritdoc/>
    public Task<MpsHorizonDto> Handle(SaveMpsHorizonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsHorizonDto> HandleCoreAsync(SaveMpsHorizonCommand request, CancellationToken cancellationToken)
    {
        var horizon = request.Id is { } id
            ? await store.HorizonAsync(id, cancellationToken).ConfigureAwait(false)
            : new MpsPlanningHorizon();
        var code = request.Code!.Trim();
        var self = horizon.Id;
        if (await horizons.AnyAsync(h => h.Code == code && h.Id != self, cancellationToken).ConfigureAwait(false))
        {
            throw MpsErrors.DuplicateCode();
        }

        var start = request.HorizonStart!.Value;
        var end = request.HorizonEnd ?? MpsTimeFences.WindowEnd(
            request.AnchorDate!.Value, request.FrozenTimeFenceDays!.Value + request.SlushyTimeFenceDays!.Value + request.LiquidTimeFenceDays!.Value);
        end = end < start ? start : end;
        if (MpsBucketPlanner.Plan(start, end, request.BucketGranularity!).Count > MpsBucketPlanner.MaxBuckets)
        {
            throw MpsErrors.TooManyBuckets();
        }

        horizon.Code = code;
        horizon.Name = request.Name!.Trim();
        horizon.IsActive = request.IsActive ?? true;
        horizon.HorizonStart = start;
        horizon.HorizonEnd = end;
        horizon.AnchorDate = request.AnchorDate!.Value;
        horizon.BucketGranularity = request.BucketGranularity!;
        horizon.FrozenTimeFenceDays = request.FrozenTimeFenceDays!.Value;
        horizon.SlushyTimeFenceDays = request.SlushyTimeFenceDays!.Value;
        horizon.LiquidTimeFenceDays = request.LiquidTimeFenceDays!.Value;
        horizon.NetDemandConsumptionRule = request.NetDemandConsumptionRule!;
        horizon.ConsumptionBackwardBuckets = request.ConsumptionBackwardBuckets ?? 1;
        horizon.ConsumptionForwardBuckets = request.ConsumptionForwardBuckets ?? 1;
        horizon.WorkingCalendarId = request.WorkingCalendarId;
        if (request.Id is null)
        {
            await horizons.AddAsync(horizon, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _ = await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<MpsHorizonDto>(horizon);
    }
}
