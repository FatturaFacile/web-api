// <copyright file="IntrastatCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The code lists of the INTRASTAT forms (the "IntrastatCodes" of the Laravel module).</summary>
public static class IntrastatCodes
{
    /// <summary>Gets the content codes of a declaration.</summary>
    public static IReadOnlyDictionary<string, string> ContentCodes { get; } = Build(
        ("0", "Fiscal and statistical data"),
        ("1", "Fiscal data only"),
        ("2", "Statistical data only"));

    /// <summary>Gets the special case codes of a declaration.</summary>
    public static IReadOnlyDictionary<string, string> SpecialCaseCodes { get; } = Build(
        ("0", "Ordinary declaration"),
        ("1", "Declaration without transactions"),
        ("2", "Declaration of a delegate"));

    /// <summary>Gets the first digit of the nature of the transaction.</summary>
    public static IReadOnlyDictionary<string, string> TransactionNatures { get; } = Build(
        ("1", "Transactions involving transfer of ownership against compensation"),
        ("2", "Return and replacement of goods after registration of the original transaction"),
        ("3", "Transactions involving transfer of ownership without compensation"),
        ("4", "Operations with a view to processing under contract"),
        ("5", "Operations following processing under contract"),
        ("6", "Particular transactions recorded for national purposes"),
        ("7", "Operations under joint defence projects or other intergovernmental production programmes"),
        ("8", "Transactions involving the supply of building materials and technical equipment"),
        ("9", "Other transactions"));

    /// <summary>Gets the letters that stand for the nature of a triangular transaction.</summary>
    public static IReadOnlyDictionary<string, string> TriangularNatureLetters { get; } = Build(
        ("A", "Triangular transaction, first step"),
        ("B", "Triangular transaction, second step"),
        ("C", "Triangular transaction, final step"));

    /// <summary>Gets the delivery terms (Incoterms 2020).</summary>
    public static IReadOnlyDictionary<string, string> DeliveryTermGroups { get; } = Build(
        ("EXW", "Ex works"),
        ("FCA", "Free carrier"),
        ("CPT", "Carriage paid to"),
        ("CIP", "Carriage and insurance paid to"),
        ("DAP", "Delivered at place"),
        ("DPU", "Delivered at place unloaded"),
        ("DDP", "Delivered duty paid"),
        ("FAS", "Free alongside ship"),
        ("FOB", "Free on board"),
        ("CFR", "Cost and freight"),
        ("CIF", "Cost, insurance and freight"));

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
        ("A", "Bank transfer"),
        ("B", "Direct debit"),
        ("C", "Card payment"),
        ("D", "Cash or cheque"),
        ("E", "Other"));

    /// <summary>Determines whether a number is a content code.</summary>
    /// <param name="code">The number.</param>
    /// <returns><see langword="true"/> when it is listed.</returns>
    public static bool IsContentCode(int code) => ContentCodes.ContainsKey(code.ToString(CultureInfo.InvariantCulture));

    /// <summary>Determines whether a number is a special case code.</summary>
    /// <param name="code">The number.</param>
    /// <returns><see langword="true"/> when it is listed.</returns>
    public static bool IsSpecialCaseCode(int code) => SpecialCaseCodes.ContainsKey(code.ToString(CultureInfo.InvariantCulture));

    private static Dictionary<string, string> Build(params (string Key, string Label)[] items) =>
        items.ToDictionary(i => i.Key, i => i.Label, StringComparer.Ordinal);
}
