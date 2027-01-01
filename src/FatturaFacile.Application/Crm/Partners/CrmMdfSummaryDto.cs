// <copyright file="CrmMdfSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>The use of a fund.</summary>
/// <param name="Allocated">The allocated amount.</param>
/// <param name="Committed">The approved and paid claims.</param>
/// <param name="Pending">The claims waiting for a decision.</param>
/// <param name="Remaining">What is left.</param>
public sealed record CrmMdfSummaryDto(decimal Allocated, decimal Committed, decimal Pending, decimal Remaining)
{
    /// <summary>Tells whether a claim in a status uses the fund.</summary>
    /// <param name="status">The claim status.</param>
    /// <returns><see langword="true"/> for approved and paid claims.</returns>
    public static bool Commits(string status) =>
        string.Equals(status, CrmMdfClaimStatuses.Approved, StringComparison.Ordinal) || string.Equals(status, CrmMdfClaimStatuses.Paid, StringComparison.Ordinal);

    /// <summary>Computes the use of a fund.</summary>
    /// <param name="fund">The fund.</param>
    /// <param name="claims">Its claims.</param>
    /// <returns>The summary.</returns>
    public static CrmMdfSummaryDto Of(CrmMdfFund fund, IReadOnlyCollection<CrmMdfClaim> claims)
    {
        ArgumentNullException.ThrowIfNull(fund);
        ArgumentNullException.ThrowIfNull(claims);
        var committed = claims.Where(c => Commits(c.Status)).Sum(c => c.Amount);
        var pending = claims.Where(c => string.Equals(c.Status, CrmMdfClaimStatuses.Submitted, StringComparison.Ordinal)).Sum(c => c.Amount);
        return new CrmMdfSummaryDto(fund.AllocatedAmount, committed, pending, fund.AllocatedAmount - committed);
    }
}
