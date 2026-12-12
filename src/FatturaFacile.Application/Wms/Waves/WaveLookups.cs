// <copyright file="WaveLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// The check of the wave planning form that needs the database: the wave rule of the company.
/// </summary>
/// <param name="rules">The wave rules.</param>
public sealed class WaveLookups(IRepository<WaveRule> rules)
{
    /// <summary>Checks the wave rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="waveRuleId">The wave rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckRuleAsync(ICollection<ValidationFailure> failures, Optional<Guid?> waveRuleId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckRuleCoreAsync(failures, waveRuleId, cancellationToken);
    }

    private async Task CheckRuleCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> waveRuleId, CancellationToken cancellationToken)
    {
        if (waveRuleId.Value is { } rule && !await rules.AnyAsync(r => r.Id == rule, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "wave_rule_id", "The selected wave rule id is invalid.");
        }
    }
}
