// <copyright file="NoDunningHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>An <see cref="IDunningHoldSource"/> that has no holds: nothing is left out of the proposal except disputed items.</summary>
public sealed class NoDunningHolds : IDunningHoldSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DunningHold>> ListAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<DunningHold>>([]);
}
