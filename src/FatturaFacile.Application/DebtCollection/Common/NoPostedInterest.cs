// <copyright file="NoPostedInterest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The posted interest while the notices of the module do not exist yet: nothing was ever posted.</summary>
public sealed class NoPostedInterest : IPostedInterestSource
{
    /// <inheritdoc/>
    public Task<decimal> PostedAsync(Guid receivableItemId, CancellationToken cancellationToken) => Task.FromResult(0m);
}
