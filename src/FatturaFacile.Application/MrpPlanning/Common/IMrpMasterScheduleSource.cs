// <copyright file="IMrpMasterScheduleSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Engine;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>The receipts of the master production schedule, demand of a run.</summary>
public interface IMrpMasterScheduleSource
{
    /// <summary>Lists the released receipts of a period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The demand lines.</returns>
    public Task<IReadOnlyList<DemandLine>> ListAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
