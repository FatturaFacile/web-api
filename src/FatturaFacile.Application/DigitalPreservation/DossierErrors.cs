// <copyright file="DossierErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The errors of the procedure dossiers.</summary>
public static class DossierErrors
{
    /// <summary>Builds the error of a dossier that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NotFound() =>
        new("preservation_dossier_not_found", "Procedure dossier not found.", parameters: null);

    /// <summary>Builds the error of a dossier that is not a draft any more.</summary>
    /// <returns>The error.</returns>
    public static ConflictException NotDraft() =>
        new("preservation_dossier_not_draft", "Only a draft dossier can be approved.");
}
