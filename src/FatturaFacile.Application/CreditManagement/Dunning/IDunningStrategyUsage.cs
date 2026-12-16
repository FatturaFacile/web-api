// <copyright file="IDunningStrategyUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>
/// Tells whether collection cases still work with a dunning strategy; read from the cases by
/// <see cref="DunningStrategyUsageReader"/>.
/// </summary>
public interface IDunningStrategyUsage
{
    /// <summary>Tells whether an open case works with a strategy.</summary>
    /// <param name="strategyId">The strategy.</param>
    /// <param name="startedOnly">Whether to count only the cases that already ran a step.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when an open case uses the strategy.</returns>
    public Task<bool> HasOpenCasesAsync(Guid strategyId, bool startedOnly, CancellationToken cancellationToken);
}
