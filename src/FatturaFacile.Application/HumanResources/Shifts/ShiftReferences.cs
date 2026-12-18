// <copyright file="ShiftReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Checks that the shift types and sequences a request points to exist (the "exists" rules of the plan).</summary>
/// <param name="types">The shift types.</param>
/// <param name="sequences">The shift sequences.</param>
public sealed class ShiftReferences(IRepository<ShiftType> types, IRepository<ShiftSequence> sequences)
{
    /// <summary>Checks a shift type.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ShiftTypeAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return ShiftTypeCoreAsync(failures, field, value, cancellationToken);
    }

    /// <summary>Checks a shift sequence.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SequenceAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return SequenceCoreAsync(failures, field, value, cancellationToken);
    }

    /// <summary>Checks the shift types of the steps of a sequence.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field of the steps.</param>
    /// <param name="steps">The steps.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StepsAsync(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<Guid?>?> steps, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return StepsCoreAsync(failures, field, steps, cancellationToken);
    }

    private async Task ShiftTypeCoreAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Or(fallback: null) is { } id && !await types.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private async Task SequenceCoreAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Or(fallback: null) is { } id && !await sequences.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private async Task StepsCoreAsync(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<Guid?>?> steps, CancellationToken cancellationToken)
    {
        if (steps.Or(fallback: null) is not { } list)
        {
            return;
        }

        var known = (await types.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToHashSet();
        for (var index = 0; index < list.Count; index++)
        {
            if (list[index] is { } id && !known.Contains(id))
            {
                var key = string.Create(CultureInfo.InvariantCulture, $"{field}.{index}");
                ContractRules.Add(failures, key, $"The selected {ContractRules.Label(key)} is invalid.");
            }
        }
    }
}
