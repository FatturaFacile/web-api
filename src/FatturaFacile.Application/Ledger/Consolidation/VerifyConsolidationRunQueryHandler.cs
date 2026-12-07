// <copyright file="VerifyConsolidationRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="VerifyConsolidationRunQuery"/>: loads the inputs of the group for the period of the run again and compares their
/// fingerprint with the one the run was made from, and checks that the debits of the saved balances and adjustments equal the credits.
/// A locked run is verified like any other.
/// </summary>
/// <param name="store">The run store.</param>
/// <param name="groups">The group store.</param>
/// <param name="loader">The inputs loader.</param>
public sealed class VerifyConsolidationRunQueryHandler(ConsolidationRunStore store, ConsolidationGroupStore groups, ConsolidationInputsLoader loader)
    : IRequestHandler<VerifyConsolidationRunQuery, ConsolidationVerificationDto>
{
    /// <summary>
    /// The issue of inputs that are not the ones of the run.
    /// </summary>
    public const string InputsChanged = "inputs_changed";

    /// <summary>
    /// The issue of figures that do not balance.
    /// </summary>
    public const string Unbalanced = "unbalanced";

    /// <inheritdoc/>
    public Task<ConsolidationVerificationDto> Handle(VerifyConsolidationRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationVerificationDto> HandleCoreAsync(VerifyConsolidationRunQuery query, CancellationToken cancellationToken)
    {
        var run = await store.GetAsync(query.RunId, cancellationToken).ConfigureAwait(false);
        var group = await groups.GetAsync(run.GroupId, cancellationToken).ConfigureAwait(false);
        var inputs = await loader.LoadAsync(group, run.FiscalPeriodId, cancellationToken).ConfigureAwait(false);
        var current = ConsolidationFingerprint.Compute(inputs);
        var movements = ConsolidatedMovements.Build(
            await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false),
            await store.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false));
        var unchanged = string.Equals(current, run.InputFingerprint, StringComparison.Ordinal);
        var balanced = decimal.Round(movements.Sum(m => m.Net), 2, MidpointRounding.AwayFromZero) == 0m;
        var issues = new List<string>();
        if (!unchanged)
        {
            issues.Add(InputsChanged);
        }

        if (!balanced)
        {
            issues.Add(Unbalanced);
        }

        return new ConsolidationVerificationDto(run.Id, issues.Count == 0, run.IsLocked, unchanged, balanced, run.InputFingerprint, current, issues);
    }
}
