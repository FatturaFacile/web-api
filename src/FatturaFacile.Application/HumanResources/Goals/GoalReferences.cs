// <copyright file="GoalReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Checks that the cycles, goals and key results a request points to exist (the "exists" rules of the goals).</summary>
/// <param name="cycles">The goal cycles.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
public sealed class GoalReferences(IRepository<GoalCycle> cycles, IRepository<Goal> goals, IRepository<GoalKeyResult> keyResults)
{
    /// <summary>Checks a goal cycle.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CycleAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return value.Or(fallback: null) is { } id ? CheckAsync(failures, field, () => cycles.AnyAsync(x => x.Id == id, cancellationToken)) : Task.CompletedTask;
    }

    /// <summary>Checks a goal.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task GoalAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return value.Or(fallback: null) is { } id ? CheckAsync(failures, field, () => goals.AnyAsync(x => x.Id == id, cancellationToken)) : Task.CompletedTask;
    }

    /// <summary>Checks a key result.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task KeyResultAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return value.Or(fallback: null) is { } id ? CheckAsync(failures, field, () => keyResults.AnyAsync(x => x.Id == id, cancellationToken)) : Task.CompletedTask;
    }

    private static async Task CheckAsync(ICollection<ValidationFailure> failures, string field, Func<Task<bool>> exists)
    {
        if (!await exists().ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
