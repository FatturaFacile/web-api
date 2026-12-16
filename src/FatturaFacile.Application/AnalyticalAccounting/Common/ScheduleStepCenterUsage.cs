// <copyright file="ScheduleStepCenterUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>A center that sends in a step of an apportionment schedule is in use (Laravel "CenterService::delete").</summary>
/// <param name="steps">The steps of the schedules.</param>
public sealed class ScheduleStepCenterUsage(IRepository<ApportionmentScheduleStep> steps) : ICenterUsageSource
{
    /// <inheritdoc/>
    public Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken) =>
        steps.AnyAsync(s => s.SourceCenterId == centerId, cancellationToken);
}
