// <copyright file="PreservationItemErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The errors of the documents kept in the batches.</summary>
public static class PreservationItemErrors
{
    /// <summary>Builds the error of a document that is not kept in a batch.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NotFound() =>
        new("preservation_item_not_found", "Preserved document not found.", parameters: null);
}
