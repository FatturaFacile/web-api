// <copyright file="ToleranceWarningFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// Builds the tolerance warning of a receipt line (Laravel "GoodsReceiptService::warning").
/// </summary>
public static class ToleranceWarningFactory
{
    /// <summary>
    /// Builds the warning of a line that is blocked or only warns.
    /// </summary>
    /// <param name="line">The receipt line.</param>
    /// <param name="orderLineId">The purchase order line.</param>
    /// <returns>The warning: the status, the variance and the tolerance that applied, in percent.</returns>
    public static ToleranceWarningDto Of(GoodsReceivingLine line, Guid orderLineId)
    {
        ArgumentNullException.ThrowIfNull(line);
        var over = ToleranceStatuses.IsOver(line.ToleranceStatus);
        return new ToleranceWarningDto(
            orderLineId,
            line.LineNumber,
            line.ToleranceStatus,
            Math.Round(line.VariancePct, 2, MidpointRounding.AwayFromZero),
            Math.Round(over ? line.OverDeliveryPctApplied : line.UnderDeliveryPctApplied, 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Determines whether a line produces a warning.
    /// </summary>
    /// <param name="line">The receipt line.</param>
    /// <returns><see langword="true"/> when the line is blocked or only warns.</returns>
    public static bool Warns(GoodsReceivingLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return ToleranceStatuses.IsBlocked(line.ToleranceStatus) || ToleranceStatuses.IsWarning(line.ToleranceStatus);
    }
}
