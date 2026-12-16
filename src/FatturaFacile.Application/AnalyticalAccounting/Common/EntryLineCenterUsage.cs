// <copyright file="EntryLineCenterUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>Reports a center as used when a line of the analytical ledger is booked on it as cost center or profit center.</summary>
/// <param name="lines">The lines of the analytical ledger.</param>
public sealed class EntryLineCenterUsage(IRepository<AnalyticalEntryLine> lines) : ICenterUsageSource
{
    /// <inheritdoc/>
    public Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken) =>
        lines.AnyAsync(l => l.CostCenterId == centerId || l.ProfitCenterId == centerId, cancellationToken);
}
