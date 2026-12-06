// <copyright file="BidCostBreakdown.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// The total cost of ownership of a bid (Laravel "BidCostBreakdown").
/// </summary>
/// <param name="NetAmount">The net amount of the quoted lines.</param>
/// <param name="ShippingCost">The shipping cost.</param>
/// <param name="InsuranceCost">The insurance cost.</param>
/// <param name="CustomsDuty">The customs duty.</param>
/// <param name="OtherLandedCharges">The other landed charges.</param>
/// <param name="LandedCost">The landed cost.</param>
/// <param name="FinancingCost">The cost (or benefit) of the payment terms.</param>
/// <param name="TotalCostOfOwnership">The landed cost plus the financing cost.</param>
public sealed record BidCostBreakdown(
    decimal NetAmount,
    decimal ShippingCost,
    decimal InsuranceCost,
    decimal CustomsDuty,
    decimal OtherLandedCharges,
    decimal LandedCost,
    decimal FinancingCost,
    decimal TotalCostOfOwnership);
