// <copyright file="SwissVatValidationTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat;

/// <summary>
/// The wording of the business errors of the SuisseTax validation.
/// </summary>
/// <param name="UidMissing">No UID-MWST is configured.</param>
/// <param name="UidChecksumInvalid">The UID-MWST has a wrong check digit.</param>
public sealed record SwissVatValidationTexts(string UidMissing, string UidChecksumInvalid)
{
    /// <summary>
    /// Gets the English wording.
    /// </summary>
    public static SwissVatValidationTexts English { get; } = new(
        "Company UID-MWST number is required for SuisseTax XML export.",
        "The Mod-11 check digit of the UID-MWST number is invalid.");
}
