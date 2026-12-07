// <copyright file="CountryVatForms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The national VAT return forms of the general ledger: the German UStVA, the Spanish models 303 and 390 and the French CA3.
/// </summary>
public static class CountryVatForms
{
    /// <summary>
    /// The German advance VAT return (Umsatzsteuer-Voranmeldung).
    /// </summary>
    public const string Ustva = "ustva";

    /// <summary>
    /// The Spanish periodic VAT return.
    /// </summary>
    public const string Modelo303 = "modelo-303";

    /// <summary>
    /// The Spanish annual VAT summary.
    /// </summary>
    public const string Modelo390 = "modelo-390";

    /// <summary>
    /// The French monthly VAT return (CA3).
    /// </summary>
    public const string Ca3 = "ca3";

    /// <summary>
    /// Gets the ISO country that files a form.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <returns>"DE", "ES" or "FR".</returns>
    /// <exception cref="ArgumentOutOfRangeException">The form is not one of the national forms.</exception>
    public static string CountryOf(string form) => form switch
    {
        Ustva => "DE",
        Modelo303 or Modelo390 => "ES",
        Ca3 => "FR",
        _ => throw new ArgumentOutOfRangeException(nameof(form), form, "The VAT return form is unknown."),
    };
}
