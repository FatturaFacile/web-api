// <copyright file="IntrastatCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Intrastat;

/// <summary>
/// The code lists of the INTRA lists, as in Allegato XI and XII of the ADM determination 493869/RU of 23 December 2021 (the
/// "IntrastatCodes" of the Laravel module).
/// </summary>
public static class IntrastatCodes
{
    /// <summary>The single CN8 code of the shipments under 1,000 euro, in place of the detailed code.</summary>
    public const string SimplifiedCombinedNomenclatureCode = "99500000";

    /// <summary>Gets the content codes of the frontespizio.</summary>
    public static IReadOnlyDictionary<string, string> ContentCodes { get; } = Build(
        ("0", "Operations of the whole month or quarter"),
        ("8", "Change of periodicity: the quarterly list covers the first month only"),
        ("9", "Change of periodicity: the quarterly list covers the first and second month"));

    /// <summary>Gets the special cases of the obliged party.</summary>
    public static IReadOnlyDictionary<string, string> SpecialCaseCodes { get; } = Build(
        ("0", "None of the cases below"),
        ("7", "First list filed"),
        ("8", "Cessation of activity or change of VAT number"),
        ("9", "First list filed by a party that, in the same period, ceased activity or changed VAT number"));

    /// <summary>Gets the nature of the transaction, column A.</summary>
    public static IReadOnlyDictionary<string, string> TransactionNatures { get; } = Build(
        ("1", "Transactions involving transfer of ownership against compensation"),
        ("2", "Return and replacement of goods after registration of the original transaction"),
        ("3", "Transactions involving transfer of ownership without compensation"),
        ("4", "Operations with a view to processing under contract"),
        ("5", "Operations following processing under contract"),
        ("7", "Operations under joint defence projects or other intergovernmental production programmes"),
        ("8", "Transactions involving the supply of building materials and technical equipment"),
        ("9", "Other transactions"));

    /// <summary>Gets the column B codes allowed for each column A code; code 8 has none.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> TransactionNatureColumnB { get; } =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["1"] = ["1", "2"],
            ["2"] = ["1", "2", "3"],
            ["3"] = ["1", "2", "3", "4"],
            ["4"] = ["1", "2"],
            ["5"] = ["1", "2"],
            ["7"] = ["1", "2"],
            ["8"] = [],
            ["9"] = ["1", "9"],
        };

    /// <summary>Gets the pairs of columns A and B that are not reported in the lists.</summary>
    public static IReadOnlyList<string> NotReportedTransactionNatures { get; } = ["12"];

    /// <summary>Gets the letters of the buyer-reseller of a triangular operation, with the column A code they stand for.</summary>
    public static IReadOnlyDictionary<string, string> TriangularNatureLetters { get; } = Build(
        ("A", "1"),
        ("B", "2"),
        ("C", "3"),
        ("D", "4"),
        ("E", "5"),
        ("F", "7"),
        ("G", "8"),
        ("H", "9"));

    /// <summary>Gets the delivery term groups with their Incoterms; the lists carry the group.</summary>
    public static IReadOnlyDictionary<string, string> DeliveryTermGroups { get; } = Build(
        ("E", "EXW"),
        ("F", "FCA, FAS, FOB"),
        ("C", "CFR, CIF, CPT, CIP"),
        ("D", "DAP, DPU"));

    /// <summary>Gets the modes of transport.</summary>
    public static IReadOnlyDictionary<string, string> TransportModes { get; } = Build(
        ("1", "Sea transport"),
        ("2", "Rail transport"),
        ("3", "Road transport"),
        ("4", "Air transport"),
        ("5", "Postal consignment"),
        ("7", "Fixed transport installations"),
        ("8", "Inland waterway transport"),
        ("9", "Own propulsion"));

    /// <summary>Gets the ways a service is supplied.</summary>
    public static IReadOnlyDictionary<string, string> SupplyModes { get; } = Build(
        ("I", "Instantaneous supply"),
        ("R", "Repeated or continuous supply"));

    /// <summary>Gets the ways a service is paid.</summary>
    public static IReadOnlyDictionary<string, string> PaymentMethods { get; } = Build(
        ("B", "Bank transfer"),
        ("A", "Credit"),
        ("X", "Other"));

    /// <summary>Determines whether a number is a content code.</summary>
    /// <param name="code">The number.</param>
    /// <returns><see langword="true"/> when it is listed.</returns>
    public static bool IsContentCode(int code) => ContentCodes.ContainsKey(code.ToString(CultureInfo.InvariantCulture));

    /// <summary>Determines whether a number is a special case code.</summary>
    /// <param name="code">The number.</param>
    /// <returns><see langword="true"/> when it is listed.</returns>
    public static bool IsSpecialCaseCode(int code) => SpecialCaseCodes.ContainsKey(code.ToString(CultureInfo.InvariantCulture));

    /// <summary>Determines whether a column A value is the letter of a triangular operation.</summary>
    /// <param name="natureA">The value.</param>
    /// <returns><see langword="true"/> for a letter of the table.</returns>
    public static bool IsTriangularNature(string? natureA) => natureA is not null && TriangularNatureLetters.ContainsKey(natureA);

    /// <summary>Gets the delivery term group of an Incoterm, or of a group.</summary>
    /// <param name="term">The Incoterm or the group.</param>
    /// <returns>The group, or <see langword="null"/> when the term has none, as for DDP.</returns>
    public static string? DeliveryGroupOf(string? term)
    {
        if (string.IsNullOrEmpty(term))
        {
            return null;
        }

        var code = term.ToUpperInvariant();
        return DeliveryTermGroups.ContainsKey(code)
            ? code
            : DeliveryTermGroups.FirstOrDefault(g => g.Value.Split(", ").Contains(code, StringComparer.Ordinal)).Key;
    }

    private static Dictionary<string, string> Build(params (string Key, string Label)[] items) =>
        items.ToDictionary(i => i.Key, i => i.Label, StringComparer.Ordinal);
}
