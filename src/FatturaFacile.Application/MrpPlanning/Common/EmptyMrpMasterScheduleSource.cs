// <copyright file="EmptyMrpMasterScheduleSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Engine;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>The schedule until the master production schedule module is ported: no demand.</summary>
public sealed class EmptyMrpMasterScheduleSource : IMrpMasterScheduleSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DemandLine>> ListAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DemandLine>>([]);
}
