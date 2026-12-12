// <copyright file="InventoryShipmentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// The refusals of the shipment routes.
/// </summary>
public static class InventoryShipmentErrors
{
    /// <summary>
    /// The code of the refusal to cancel a shipment that is delivered, returned or cancelled.
    /// </summary>
    public const string NotCancellable = "inventory_shipment_not_cancellable";

    /// <summary>
    /// The code of the refusal to cancel, with a carrier that cannot, a shipment the carrier picked up.
    /// </summary>
    public const string CancelUnsupported = "inventory_shipment_cancel_unsupported";

    /// <summary>
    /// Creates the refusal to cancel a shipment that is final or sent back.
    /// </summary>
    /// <param name="status">The status of the shipment.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException ShipmentNotCancellable(string status) =>
        new(
            NotCancellable,
            string.Format(CultureInfo.InvariantCulture, "A {0} shipment cannot be cancelled.", status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// Creates the refusal to cancel a picked-up shipment with a carrier that has no cancellation API.
    /// </summary>
    /// <param name="code">The code of the carrier.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException CarrierCannotCancel(string code) =>
        new(
            CancelUnsupported,
            string.Format(CultureInfo.InvariantCulture, "Carrier [{0}] cannot cancel a shipment that has been picked up.", code),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });
}
