// <copyright file="IPostedInterestSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// The interest already charged to a customer on an open item through a notice. <see cref="NoticeInterestLedger"/> reads it from the lines
/// of the notices that posted a charge to the ledger and were not cancelled.
/// </summary>
public interface IPostedInterestSource
{
    /// <summary>Gets the interest already posted on an open item.</summary>
    /// <param name="receivableItemId">The open item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The interest, zero when none was posted.</returns>
    public Task<decimal> PostedAsync(Guid receivableItemId, CancellationToken cancellationToken);
}
