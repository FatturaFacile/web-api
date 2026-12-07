// <copyright file="IMemberLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the posted figures of a member company of a consolidation group. The member is another tenant than the active one, so the
/// implementation reads in the scope of that tenant.
/// </summary>
public interface IMemberLedgerReader
{
    /// <summary>
    /// Reads the figures of a member.
    /// </summary>
    /// <param name="tenantId">The tenant of the member.</param>
    /// <param name="yearStart">The first day of the fiscal year of the member.</param>
    /// <param name="periodEnd">The last day of the period of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currency and the balances of the member.</returns>
    public Task<MemberLedger> ReadAsync(Guid tenantId, DateOnly yearStart, DateOnly periodEnd, CancellationToken cancellationToken);
}
