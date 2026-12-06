// <copyright file="RfqLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Loads the RFQs of the active tenant (another tenant's RFQ does not exist for the caller).
/// </summary>
/// <param name="rfqs">The RFQ repository.</param>
public sealed class RfqLoader(IRepository<Rfq> rfqs)
{
    /// <summary>
    /// Loads an RFQ.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The RFQ.</returns>
    /// <exception cref="EntityNotFoundException">The RFQ does not exist in the tenant (404).</exception>
    public async Task<Rfq> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await rfqs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Rfq), id);
}
