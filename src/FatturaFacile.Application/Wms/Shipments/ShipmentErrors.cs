// <copyright file="ShipmentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The refusals of shipments.
/// </summary>
public static class ShipmentErrors
{
    /// <summary>Builds the refusal of an unknown shipment.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new("wms_shipment_not_found", "The shipment does not exist.", parameters: null);

    /// <summary>Builds the refusal of an inactive service.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ServiceInactive() =>
        new("wms_shipment_service_inactive", "carrier_service_id", "The carrier service is not active.");

    /// <summary>Builds the refusal of unknown units.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnitUnknown() =>
        new("wms_shipment_unit_unknown", "load_unit_ids", "One or more load units do not exist.");

    /// <summary>Builds the refusal of units that are on a shipment.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnitAlreadyShipped() =>
        new("wms_shipment_unit_already_shipped", "load_unit_ids", "One or more load units are already on a shipment.");

    /// <summary>Builds the refusal of a unit that is not staged.</summary>
    /// <param name="lpn">The unit.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnitNotStaged(string lpn) =>
        new(
            "wms_shipment_unit_not_staged",
            "load_unit_ids",
            $"The unit {lpn} is not staged in the warehouse of the shipment.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["lpn"] = lpn });

    /// <summary>Builds the refusal of a too heavy shipment.</summary>
    /// <param name="max">The maximum of the service.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ServiceMaxWeight(decimal max)
    {
        var text = max.ToString("0.###", CultureInfo.InvariantCulture);
        return new(
            "wms_shipment_service_max_weight",
            "load_unit_ids",
            $"The chargeable weight exceeds the maximum of the service ({text} kg).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["max"] = text });
    }

    /// <summary>Builds the refusal of an operation in the current state.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Status(string state) =>
        new(
            "wms_shipment_status_not_allowed",
            "status",
            $"The operation is not allowed for a shipment in the state {state}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = state });

    /// <summary>Builds the refusal of deleting a carrier service with shipments.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException ServiceInUse() =>
        new("wms_carrier_service_in_use", "The service has shipments: deactivate it instead of deleting it.");
}
