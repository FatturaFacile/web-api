// <copyright file="PalletErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The refusals of pallet consolidation.
/// </summary>
public static class PalletErrors
{
    /// <summary>Builds the refusal of an unknown pallet.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new("wms_pallet_build_not_found", "The pallet build does not exist.", parameters: null);

    /// <summary>Builds the refusal of an empty plan.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NothingToBuild() =>
        new("wms_pallet_nothing_to_build", "There are no closed parcels to put on a pallet.");

    /// <summary>Builds the refusal of a pallet that is not built.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NotBuilt() => new("wms_pallet_not_built", "This pallet is not built any more.");

    /// <summary>Builds the refusal of dissolving a pallet that moves on.</summary>
    /// <param name="status">The state of the load unit.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AlreadyMoving(string status) =>
        new(
            "wms_pallet_already_moving",
            "status",
            $"The pallet cannot be dissolved: its load unit is {status}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });
}
