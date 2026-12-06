// <copyright file="ShipmentResidualModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// What to do with the residual of a partially shipped order line (Laravel "SalesOrderFulfillmentService::ResidualModes").
/// The order lines have no backorder or cancelled-quantity columns yet: every mode is accepted and behaves as
/// <see cref="KeepOpen"/>, the residual stays open on the line.
/// </summary>
public static class ShipmentResidualModes
{
    /// <summary>
    /// The residual stays open on the line.
    /// </summary>
    public const string KeepOpen = "keep_open";

    /// <summary>
    /// The residual is split into a backorder line (not ported: behaves as <see cref="KeepOpen"/>).
    /// </summary>
    public const string Backorder = "backorder";

    /// <summary>
    /// The residual is cancelled (not ported: behaves as <see cref="KeepOpen"/>).
    /// </summary>
    public const string CancelResidual = "cancel_residual";

    /// <summary>
    /// Gets the accepted modes.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [KeepOpen, Backorder, CancelResidual];
}
