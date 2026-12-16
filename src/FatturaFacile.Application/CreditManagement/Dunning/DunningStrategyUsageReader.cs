// <copyright file="DunningStrategyUsageReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Tells whether collection cases still work with a dunning strategy, from the cases themselves.</summary>
/// <param name="cases">The cases.</param>
public sealed class DunningStrategyUsageReader(IRepository<CreditCollectionCase> cases) : IDunningStrategyUsage
{
    /// <inheritdoc/>
    public Task<bool> HasOpenCasesAsync(Guid strategyId, bool startedOnly, CancellationToken cancellationToken) =>
        startedOnly
            ? cases.AnyAsync(c => c.StrategyId == strategyId && c.CurrentStepOrder > 0 && c.Status != CreditCaseStatuses.Resolved && c.Status != CreditCaseStatuses.WrittenOff, cancellationToken)
            : cases.AnyAsync(c => c.StrategyId == strategyId && c.Status != CreditCaseStatuses.Resolved && c.Status != CreditCaseStatuses.WrittenOff, cancellationToken);
}
