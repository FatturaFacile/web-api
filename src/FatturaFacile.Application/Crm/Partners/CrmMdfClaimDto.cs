// <copyright file="CrmMdfClaimDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>A claim against a fund.</summary>
/// <param name="Id">The id.</param>
/// <param name="FundId">The fund.</param>
/// <param name="Activity">The activity.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Status">The status.</param>
/// <param name="ActivityDate">The day of the activity.</param>
/// <param name="DecisionReason">The reason of a rejection.</param>
/// <param name="PaidAt">When it was paid.</param>
public sealed record CrmMdfClaimDto(
    Guid Id,
    Guid FundId,
    string Activity,
    decimal Amount,
    string Status,
    DateOnly? ActivityDate,
    string? DecisionReason,
    DateTime? PaidAt)
{
    /// <summary>Builds the answer of a claim.</summary>
    /// <param name="claim">The claim.</param>
    /// <returns>The answer.</returns>
    public static CrmMdfClaimDto From(CrmMdfClaim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return new CrmMdfClaimDto(claim.Id, claim.FundId, claim.Activity, claim.Amount, claim.Status, claim.ActivityDate, claim.DecisionReason, claim.PaidAt);
    }
}
