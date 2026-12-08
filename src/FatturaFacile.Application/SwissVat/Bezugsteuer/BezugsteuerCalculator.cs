// <copyright file="BezugsteuerCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Works out the reverse-charge tax of a service bought from a foreign supplier: the rate in force on the invoice date (or the
/// rate that was typed in), the tax rounded the Swiss way, the part that can be deducted and the box of the form.
/// </summary>
public static class BezugsteuerCalculator
{
    /// <summary>
    /// Gives the wire key of a service category (for example "software_cloud").
    /// </summary>
    /// <param name="category">The category found by the detector.</param>
    /// <returns>The key the API uses.</returns>
    public static string CategoryKey(BezugsteuerCategory category) => category switch
    {
        BezugsteuerCategory.SoftwareCloud => "software_cloud",
        BezugsteuerCategory.Consulting => "consulting",
        BezugsteuerCategory.ItServices => "it_services",
        BezugsteuerCategory.Telecom => "telecom",
        BezugsteuerCategory.Royalties => "royalties",
        BezugsteuerCategory.Marketing => "marketing",
        BezugsteuerCategory.ImportService => "import_service",
        BezugsteuerCategory.OtherCrossBorderService => SwissVatVocabulary.ServiceOther,
        _ => SwissVatVocabulary.ServiceOther,
    };

    /// <summary>
    /// Gives the category of a wire key; an unknown key is the generic cross-border service.
    /// </summary>
    /// <param name="key">The key the API uses (for example "software_cloud").</param>
    /// <returns>The category.</returns>
    public static BezugsteuerCategory CategoryOf(string? key) => key switch
    {
        "software_cloud" => BezugsteuerCategory.SoftwareCloud,
        "consulting" => BezugsteuerCategory.Consulting,
        "it_services" => BezugsteuerCategory.ItServices,
        "telecom" => BezugsteuerCategory.Telecom,
        "royalties" => BezugsteuerCategory.Royalties,
        "marketing" => BezugsteuerCategory.Marketing,
        "import_service" => BezugsteuerCategory.ImportService,
        _ => BezugsteuerCategory.OtherCrossBorderService,
    };

    /// <summary>
    /// Gives the status of a wire value; an unknown value is "detected".
    /// </summary>
    /// <param name="status">The status of an entry.</param>
    /// <returns>The status of the calculation engine.</returns>
    public static BezugsteuerStatus StatusOf(string? status) => status switch
    {
        SwissVatVocabulary.BezugsteuerConfirmed => BezugsteuerStatus.Confirmed,
        SwissVatVocabulary.BezugsteuerExcluded => BezugsteuerStatus.Excluded,
        SwissVatVocabulary.BezugsteuerDeclared => BezugsteuerStatus.Declared,
        _ => BezugsteuerStatus.Detected,
    };

    /// <summary>
    /// Works out the tax of a net amount.
    /// </summary>
    /// <param name="netAmountChf">The net amount in Swiss francs.</param>
    /// <param name="invoiceDate">The date of the invoice, which decides the rate schedule.</param>
    /// <param name="requestedRate">The rate that was typed in, or <see langword="null"/> for the standard rate of the date.</param>
    /// <param name="settings">The Swiss VAT settings: the accounting method decides whether the tax is deductible and the rounding mode how it is rounded.</param>
    /// <returns>The rate, the tax, the deductible input tax and the box.</returns>
    public static BezugsteuerFigures Compute(decimal netAmountChf, DateOnly invoiceDate, decimal? requestedRate, SwissVatConfigValues settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var epoch = SwissVatRateSchedule.ForDate(invoiceDate);
        var rate = Math.Round(requestedRate ?? epoch.StandardRate, 2, MidpointRounding.AwayFromZero);

        // The acquisition tax is always rounded to 0.05, whatever the rounding mode of the returns.
        var tax = SwissVatRateSchedule.RoundSwiss(netAmountChf * rate / 100m);
        var deductible = string.Equals(settings.AccountingMethod, SwissVatVocabulary.AccountingEffective, StringComparison.Ordinal) ? tax : 0m;
        return new BezugsteuerFigures(rate, tax, deductible, epoch.BezugsteuerBox);
    }
}
