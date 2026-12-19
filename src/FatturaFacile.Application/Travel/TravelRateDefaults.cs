// <copyright file="TravelRateDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// The reference rates of a jurisdiction. The values are the statutory or customary ones (Italy: art. 51 TUIR tax-free thresholds;
/// Switzerland: flat daily rate of CHF 75 with breakfast 15, lunch 30 and dinner 30) and are meant to be reviewed against the policy
/// of the company.
/// </summary>
public static class TravelRateDefaults
{
    /// <summary>The note stored with every reference row.</summary>
    public const string Note = "Reference value: confirm it against the current regulation and the policy of the company.";

    /// <summary>Gets the reference per-diem rates of a jurisdiction and year, without tenant.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="year">The year.</param>
    /// <returns>The rates.</returns>
    public static IReadOnlyList<TravelPerDiemRate> PerDiem(string jurisdiction, int year)
    {
        var swiss = string.Equals(jurisdiction, TravelJurisdictions.Switzerland, StringComparison.Ordinal);
        var currency = TravelJurisdictions.CurrencyOf(jurisdiction);
        return
        [
            Row(TravelRateScopes.Domestic, swiss, jurisdiction, year, currency, swiss ? 75.00m : 46.48m),
            Row(TravelRateScopes.Abroad, swiss, jurisdiction, year, currency, swiss ? 75.00m : 77.47m),
        ];
    }

    /// <summary>Gets the reference mileage rates of a jurisdiction and year, without tenant.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="year">The year.</param>
    /// <returns>The rates.</returns>
    public static IReadOnlyList<TravelMileageRate> Mileage(string jurisdiction, int year)
    {
        var swiss = string.Equals(jurisdiction, TravelJurisdictions.Switzerland, StringComparison.Ordinal);
        var currency = TravelJurisdictions.CurrencyOf(jurisdiction);
        return
        [
            Mileage(jurisdiction, year, currency, TravelVehicleTypes.Car, swiss ? 0.7000m : 0.4000m),
            Mileage(jurisdiction, year, currency, TravelVehicleTypes.Motorcycle, swiss ? 0.4000m : 0.2000m),
        ];
    }

    private static TravelPerDiemRate Row(string scope, bool swiss, string jurisdiction, int year, string currency, decimal daily) => new()
    {
        Jurisdiction = jurisdiction,
        Year = year,
        Scope = scope,
        Country = null,
        Currency = currency,
        DailyAmount = daily,
        TaxFreeDailyAmount = swiss ? null : daily,
        LodgingDeductionPercent = swiss ? 0m : 33.3333m,
        BreakfastDeductionPercent = swiss ? 20m : 0m,
        MealDeductionPercent = swiss ? 40m : 33.3333m,
        DeductEachMeal = swiss,
        Notes = Note,
    };

    private static TravelMileageRate Mileage(string jurisdiction, int year, string currency, string vehicle, decimal ratePerKm) => new()
    {
        Jurisdiction = jurisdiction,
        Year = year,
        VehicleType = vehicle,
        Currency = currency,
        RatePerKm = ratePerKm,
        Notes = Note,
    };
}
