// <copyright file="ManifestErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// The errors of carrier manifests.
/// </summary>
public static class ManifestErrors
{
    /// <summary>The manifest does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new("wms_manifest_not_found", "The manifest does not exist.", parameters: null);

    /// <summary>No labelled shipment of the carrier waits for a manifest.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Empty() =>
        new("wms_manifest_empty", "There is no labelled shipment of this carrier to put on a manifest.");
}
