// <copyright file="WmsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// The errors of the WMS module: every code is the key "problems.&lt;code&gt;" of the translations.
/// </summary>
public static class WmsErrors
{
    /// <summary>The code of a dock door that does not exist.</summary>
    public const string DockDoorNotFoundCode = "wms_dock_door_not_found";

    /// <summary>The code of a carrier service that does not exist.</summary>
    public const string CarrierServiceNotFoundCode = "wms_carrier_service_not_found";

    /// <summary>The code of a carton type that does not exist.</summary>
    public const string CartonTypeNotFoundCode = "wms_carton_type_not_found";

    /// <summary>The code of a carton whose maximum weight is not above its tare.</summary>
    public const string CartonMaxBelowTareCode = "wms_carton_max_below_tare";

    /// <summary>Gets the error of a dock door that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException DockDoorNotFound() => new(DockDoorNotFoundCode, "The dock door does not exist.", parameters: null);

    /// <summary>Gets the error of a carrier service that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CarrierServiceNotFound() => new(CarrierServiceNotFoundCode, "The carrier service does not exist.", parameters: null);

    /// <summary>Gets the error of a carton type that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CartonTypeNotFound() => new(CartonTypeNotFoundCode, "The carton type does not exist.", parameters: null);

    /// <summary>Gets the error of a carton whose maximum weight does not exceed its tare.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CartonMaxBelowTare() =>
        new(CartonMaxBelowTareCode, "max_weight_kg", "The maximum weight must be greater than the tare weight.");
}
