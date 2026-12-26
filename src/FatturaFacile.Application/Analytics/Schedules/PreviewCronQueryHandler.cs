// <copyright file="PreviewCronQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Computes the next five runs.</summary>
/// <param name="time">The clock.</param>
public sealed class PreviewCronQueryHandler(TimeProvider time) : IRequestHandler<PreviewCronQuery, CronPreviewDto>
{
    private const int Runs = 5;

    /// <inheritdoc/>
    public Task<CronPreviewDto> Handle(PreviewCronQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var zone = ScheduleTimes.Zone(request.Timezone ?? ScheduleVocabulary.DefaultTimezone)!;
        var runs = CronSchedule.Parse(request.CronExpression)!.Next(zone, time.GetUtcNow().UtcDateTime, Runs);
        return Task.FromResult(new CronPreviewDto(runs));
    }
}
