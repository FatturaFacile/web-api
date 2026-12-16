// <copyright file="NoDunningStrategyUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>The strategy usage while the collection cases are not ported: no case exists, so no strategy is in use.</summary>
public sealed class NoDunningStrategyUsage : IDunningStrategyUsage
{
    /// <inheritdoc/>
    public Task<bool> HasOpenCasesAsync(Guid strategyId, bool startedOnly, CancellationToken cancellationToken) => Task.FromResult(false);
}
