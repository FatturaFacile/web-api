// <copyright file="ReturnReasonCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The return reasons of ISO 20022, CBI and LSV (Laravel "ReasonCodeCatalog").</summary>
public static class ReturnReasonCatalog
{
    private static readonly (string Code, bool Fault, bool Retry)[] IsoReasons =
    [
        ("AM04", true, true), ("MS02", true, false), ("MS03", true, false), ("MD01", true, false), ("MD02", false, true),
        ("MD06", true, false), ("MD07", true, false), ("AC01", false, true), ("AC04", true, false), ("AC06", true, true),
        ("AG01", true, false), ("AG02", false, true), ("AM05", false, false), ("BE05", false, true), ("FF01", false, true),
        ("RR01", false, true), ("SL01", true, false), ("SP01", true, false), ("SP02", true, false), ("NARR", true, false),
    ];

    private static readonly string[] CbiReasons = ["AM04", "AC04", "AC06", "MS02", "AG01", "SP01", "MD01", "MS03", "AC01", "MD07", "AM05", "RR01", "SL01", "MD02"];

    private static readonly string[] LsvReasons = ["AM04", "AC04", "MD01", "MS02", "AM05", "AC01", "SP01", "AC06", "MD06"];

    /// <summary>Gets every reason, ordered by source and code.</summary>
    public static IReadOnlyList<ReturnReasonCode> All { get; } = Build();

    private static IReadOnlyList<ReturnReasonCode> Build()
    {
        var iso = IsoReasons.Select(r => Row(r.Code, "ISO", r.Code));
        var cbi = CbiReasons.Select((code, index) => Row(Number(index), "CBI", code));
        var lsv = LsvReasons.Select((code, index) => Row(Number(index), "LSV", code));
        return [.. iso.Concat(cbi).Concat(lsv).OrderBy(r => r.Source, StringComparer.Ordinal).ThenBy(r => r.Code, StringComparer.Ordinal)];
    }

    private static string Number(int index) => (index + 1).ToString("00", CultureInfo.InvariantCulture);

    private static ReturnReasonCode Row(string code, string source, string isoCode)
    {
        var (_, fault, retry) = Array.Find(IsoReasons, r => string.Equals(r.Code, isoCode, StringComparison.Ordinal));
        return new ReturnReasonCode(code, source, isoCode, "collections.reason." + isoCode, fault, retry);
    }
}
