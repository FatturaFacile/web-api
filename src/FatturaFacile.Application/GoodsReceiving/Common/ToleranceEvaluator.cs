// <copyright file="ToleranceEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The delivery tolerance check of one order line (Laravel "ToleranceEvaluator", pure calculation).
/// </summary>
/// <remarks>
/// The cumulative quantity is the quantity received before plus the one received now minus the one rejected; the variance is
/// (cumulative - ordered) / ordered x 100. Over-delivery: the variance exceeds the over tolerance. Under-delivery counts only
/// for a final delivery (it closes the order line): the shortfall exceeds the under tolerance. In "warn" mode the delivery is
/// posted with a warning; in "block_require_buyer_approval" mode it is held until a buyer authorises it, and an authorised
/// blocked line reads "approved_override".
/// </remarks>
public static class ToleranceEvaluator
{
    /// <summary>The scale of the quantities and of the variance.</summary>
    public const int Scale = 4;

    /// <summary>
    /// Checks the tolerance of a line.
    /// </summary>
    /// <param name="quantities">The quantities of the delivery.</param>
    /// <param name="tolerance">The tolerance that applies.</param>
    /// <param name="isFinalDelivery">Whether the delivery closes the order line.</param>
    /// <param name="authorised">Whether a buyer already authorised the blocked line.</param>
    /// <returns>The status and the variance.</returns>
    public static ToleranceEvaluation Evaluate(DeliveryQuantities quantities, EffectiveTolerance tolerance, bool isFinalDelivery, bool authorised = false)
    {
        ArgumentNullException.ThrowIfNull(quantities);
        ArgumentNullException.ThrowIfNull(tolerance);
        var cumulative = Round(quantities.PreviouslyReceived + quantities.Received - quantities.Rejected);
        var variance = quantities.Ordered > 0m ? Round((cumulative - quantities.Ordered) / quantities.Ordered * 100m) : 0m;
        var blocking = string.Equals(tolerance.Mode, EnforcementModes.BlockRequireBuyerApproval, StringComparison.Ordinal);
        var status = ToleranceStatuses.WithinTolerance;
        if (variance > tolerance.Over)
        {
            status = blocking ? ToleranceStatuses.OverToleranceBlocked : ToleranceStatuses.OverToleranceWarning;
        }
        else if (isFinalDelivery && -variance > tolerance.Under)
        {
            status = blocking ? ToleranceStatuses.UnderToleranceBlocked : ToleranceStatuses.UnderToleranceWarning;
        }

        if (authorised && ToleranceStatuses.IsBlocked(status))
        {
            status = ToleranceStatuses.ApprovedOverride;
        }

        return new ToleranceEvaluation(status, variance);
    }

    /// <summary>
    /// Rounds a quantity to the scale of the module, half away from zero.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, Scale, MidpointRounding.AwayFromZero);
}
