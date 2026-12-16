// <copyright file="IPostedInterestSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// The interest already charged to a customer on an open item through a notice. Notices arrive with a later slice of the module
/// (T1-92/T1-93): until then <see cref="NoPostedInterest"/> answers zero and the calculation reports no interest posted.
/// </summary>
public interface IPostedInterestSource
{
    /// <summary>Gets the interest already posted on an open item.</summary>
    /// <param name="receivableItemId">The open item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The interest, zero when none was posted.</returns>
    public Task<decimal> PostedAsync(Guid receivableItemId, CancellationToken cancellationToken);
}
