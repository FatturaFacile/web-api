// <copyright file="UsSalesTaxRateCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Globalization;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The reference data the US sales tax preload copies into a tenant (Laravel "UsSalesTaxRateCatalog"): the 50 states and the
/// District of Columbia with their name, state level base rate and whether the shipping charge is taxed, and the state each ZIP
/// code range belongs to. The figures are indicative reference data; a tenant adjusts its own rows.
/// </summary>
public static class UsSalesTaxRateCatalog
{
    /// <summary>
    /// The first day the catalog rates are in force.
    /// </summary>
    public static readonly DateOnly EffectiveFrom = new(2025, 1, 1);

    private static readonly (string State, int From, int To)[] ZipRanges =
    [
        ("MA", 10, 27), ("RI", 28, 29), ("NH", 30, 38), ("ME", 39, 49), ("VT", 50, 59), ("CT", 60, 69), ("NJ", 70, 89),
        ("NY", 100, 149), ("PA", 150, 196), ("DE", 197, 199), ("DC", 200, 200), ("VA", 201, 201), ("DC", 202, 205),
        ("MD", 206, 219), ("VA", 220, 246), ("WV", 247, 268), ("NC", 270, 289), ("SC", 290, 299), ("GA", 300, 319),
        ("FL", 320, 349), ("AL", 350, 369), ("TN", 370, 385), ("MS", 386, 397), ("GA", 398, 399), ("KY", 400, 427),
        ("OH", 430, 459), ("IN", 460, 479), ("MI", 480, 499), ("IA", 500, 528), ("WI", 530, 549), ("MN", 550, 567),
        ("SD", 570, 577), ("ND", 580, 588), ("MT", 590, 599), ("IL", 600, 629), ("MO", 630, 658), ("KS", 660, 679),
        ("NE", 680, 693), ("LA", 700, 714), ("AR", 716, 729), ("OK", 730, 749), ("TX", 750, 799), ("CO", 800, 816),
        ("WY", 820, 831), ("ID", 832, 838), ("UT", 840, 847), ("AZ", 850, 865), ("NM", 870, 884), ("TX", 885, 885),
        ("NV", 889, 898), ("CA", 900, 961), ("HI", 967, 968), ("OR", 970, 979), ("WA", 980, 994), ("AK", 995, 999),
    ];

    /// <summary>
    /// Gets the states by code (ordinal, upper case).
    /// </summary>
    public static IReadOnlyDictionary<string, UsStateTaxInfo> States { get; } = new Dictionary<string, UsStateTaxInfo>(StringComparer.Ordinal)
    {
        ["AL"] = new("Alabama", 4m, TaxesShipping: false),
        ["AK"] = new("Alaska", 0m, TaxesShipping: false),
        ["AZ"] = new("Arizona", 5.6m, TaxesShipping: false),
        ["AR"] = new("Arkansas", 6.5m, TaxesShipping: true),
        ["CA"] = new("California", 7.25m, TaxesShipping: false),
        ["CO"] = new("Colorado", 2.9m, TaxesShipping: false),
        ["CT"] = new("Connecticut", 6.35m, TaxesShipping: true),
        ["DE"] = new("Delaware", 0m, TaxesShipping: false),
        ["DC"] = new("District of Columbia", 6m, TaxesShipping: true),
        ["FL"] = new("Florida", 6m, TaxesShipping: false),
        ["GA"] = new("Georgia", 4m, TaxesShipping: false),
        ["HI"] = new("Hawaii", 4m, TaxesShipping: true),
        ["ID"] = new("Idaho", 6m, TaxesShipping: false),
        ["IL"] = new("Illinois", 6.25m, TaxesShipping: false),
        ["IN"] = new("Indiana", 7m, TaxesShipping: false),
        ["IA"] = new("Iowa", 6m, TaxesShipping: false),
        ["KS"] = new("Kansas", 6.5m, TaxesShipping: true),
        ["KY"] = new("Kentucky", 6m, TaxesShipping: false),
        ["LA"] = new("Louisiana", 5m, TaxesShipping: false),
        ["ME"] = new("Maine", 5.5m, TaxesShipping: false),
        ["MD"] = new("Maryland", 6m, TaxesShipping: false),
        ["MA"] = new("Massachusetts", 6.25m, TaxesShipping: false),
        ["MI"] = new("Michigan", 6m, TaxesShipping: true),
        ["MN"] = new("Minnesota", 6.875m, TaxesShipping: false),
        ["MS"] = new("Mississippi", 7m, TaxesShipping: false),
        ["MO"] = new("Missouri", 4.225m, TaxesShipping: false),
        ["MT"] = new("Montana", 0m, TaxesShipping: false),
        ["NE"] = new("Nebraska", 5.5m, TaxesShipping: false),
        ["NV"] = new("Nevada", 6.85m, TaxesShipping: false),
        ["NH"] = new("New Hampshire", 0m, TaxesShipping: false),
        ["NJ"] = new("New Jersey", 6.625m, TaxesShipping: false),
        ["NM"] = new("New Mexico", 4.875m, TaxesShipping: true),
        ["NY"] = new("New York", 4m, TaxesShipping: false),
        ["NC"] = new("North Carolina", 4.75m, TaxesShipping: false),
        ["ND"] = new("North Dakota", 5m, TaxesShipping: false),
        ["OH"] = new("Ohio", 5.75m, TaxesShipping: false),
        ["OK"] = new("Oklahoma", 4.5m, TaxesShipping: false),
        ["OR"] = new("Oregon", 0m, TaxesShipping: false),
        ["PA"] = new("Pennsylvania", 6m, TaxesShipping: false),
        ["RI"] = new("Rhode Island", 7m, TaxesShipping: false),
        ["SC"] = new("South Carolina", 6m, TaxesShipping: false),
        ["SD"] = new("South Dakota", 4.2m, TaxesShipping: true),
        ["TN"] = new("Tennessee", 7m, TaxesShipping: false),
        ["TX"] = new("Texas", 6.25m, TaxesShipping: true),
        ["UT"] = new("Utah", 6.1m, TaxesShipping: false),
        ["VT"] = new("Vermont", 6m, TaxesShipping: false),
        ["VA"] = new("Virginia", 5.3m, TaxesShipping: false),
        ["WA"] = new("Washington", 6.5m, TaxesShipping: true),
        ["WV"] = new("West Virginia", 6m, TaxesShipping: true),
        ["WI"] = new("Wisconsin", 5m, TaxesShipping: true),
        ["WY"] = new("Wyoming", 4m, TaxesShipping: false),
    }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a text is the code of a state of the catalog (case-sensitive).
    /// </summary>
    /// <param name="state">The text.</param>
    /// <returns><see langword="true"/> for a known state.</returns>
    public static bool IsState(string? state) => state is not null && States.ContainsKey(state);

    /// <summary>
    /// Finds the state a ZIP code belongs to from its first three digits.
    /// </summary>
    /// <param name="zip">The ZIP code ("94105" or "94105-1234").</param>
    /// <returns>The state code, or <see langword="null"/> when the ZIP code is malformed or unassigned.</returns>
    public static string? StateOfZip(string? zip)
    {
        if (zip is null || zip.Length < 3 || zip.AsSpan(0, 3).ContainsAnyExceptInRange('0', '9'))
        {
            return null;
        }

        var prefix = int.Parse(zip.AsSpan(0, 3), NumberStyles.None, CultureInfo.InvariantCulture);
        foreach (var (state, from, to) in ZipRanges)
        {
            if (prefix >= from && prefix <= to)
            {
                return state;
            }
        }

        return null;
    }
}
