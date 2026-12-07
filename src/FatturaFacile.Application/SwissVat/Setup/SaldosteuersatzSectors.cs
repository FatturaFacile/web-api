// <copyright file="SaldosteuersatzSectors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// The catalog of the flat rate (Saldosteuersatz) sectors a Swiss VAT configuration can pick from (Laravel
/// "saldosteuersatzSectors"). The rates are indicative: the authoritative list is published by the Federal Tax Administration and
/// changes over time, so a configuration stores the chosen rate itself.
/// </summary>
public static class SaldosteuersatzSectors
{
    /// <summary>
    /// Gets the sectors, ordered by rate and then by code.
    /// </summary>
    public static IReadOnlyList<SssSectorDto> All { get; } =
    [
        new("retail_food", "Retail trade in food and beverages", 0.6m),
        new("wholesale_trade", "Wholesale trade", 0.6m),
        new("food_production", "Production of food and beverages", 1.3m),
        new("construction_trades", "Construction and building trades", 2.0m),
        new("hospitality", "Hotels and restaurants", 3.8m),
        new("personal_services", "Personal services and crafts", 4.5m),
        new("it_consulting", "IT services and consulting", 5.9m),
        new("professional_services", "Professional and advisory services", 6.2m),
    ];
}
