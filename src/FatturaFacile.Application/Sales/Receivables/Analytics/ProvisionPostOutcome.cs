// <copyright file="ProvisionPostOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// The result of a provision adjustment before it is saved: the figures and, when something was booked, the new posting.
/// </summary>
/// <param name="TotalProvision">The provision the open receivables require.</param>
/// <param name="PreviousProvision">The provision booked so far in the currency.</param>
/// <param name="AdjustmentAmount">The difference between the two.</param>
/// <param name="Posting">The posting that records the adjustment; <see langword="null"/> when the adjustment is zero.</param>
public sealed record ProvisionPostOutcome(decimal TotalProvision, decimal PreviousProvision, decimal AdjustmentAmount, ReceivableProvisionPosting? Posting)
{
    /// <summary>
    /// Gets a value indicating whether an adjustment was booked.
    /// </summary>
    public bool Posted => Posting is not null;

    /// <summary>
    /// Builds the response of the endpoint; call it after the posting is saved so that its audit fields are set.
    /// </summary>
    /// <returns>The result DTO.</returns>
    public ProvisionPostResultDto ToDto() =>
        new(Posted, TotalProvision, PreviousProvision, AdjustmentAmount, Posting is null ? null : ReceivableProjection.ToDto(Posting));
}
