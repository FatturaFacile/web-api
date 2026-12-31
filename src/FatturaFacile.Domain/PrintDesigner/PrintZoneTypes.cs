// <copyright file="PrintZoneTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The regulatory areas of a page that the designer locks.</summary>
public static class PrintZoneTypes
{
    /// <summary>The Swiss payment part: 210 x 105 mm at the bottom of the last page.</summary>
    public const string SwissQrBill = "swiss_qr_bill_bottom_105mm";

    /// <summary>The protected legal footer of the Italian courtesy copy.</summary>
    public const string ItalianCourtesyFooter = "italian_fattura_pa_courtesy_footer";

    /// <summary>The height of the Swiss payment part (SIX Implementation Guidelines QR-bill).</summary>
    public const double QrBillHeightMm = 105d;

    /// <summary>The width of the Swiss payment part.</summary>
    public const double QrBillWidthMm = 210d;

    /// <summary>The height of the courtesy footer.</summary>
    public const double CourtesyFooterHeightMm = 20d;

    /// <summary>The font a zone enforces by default.</summary>
    public const string DefaultFont = "Liberation Sans";

    /// <summary>Gets every zone type.</summary>
    public static IReadOnlyList<string> All { get; } = [SwissQrBill, ItalianCourtesyFooter];

    /// <summary>Gets the fonts a zone can enforce.</summary>
    public static IReadOnlyList<string> Fonts { get; } = ["Liberation Sans", "Arial", "Helvetica"];

    /// <summary>Gets the locked dimensions of a zone as the JSON stored with it.</summary>
    /// <param name="type">The zone type.</param>
    /// <returns>The JSON object with the width, the height and the anchor.</returns>
    public static string LockedDimensionsJson(string type) => string.Equals(type, SwissQrBill, StringComparison.Ordinal)
        ? /*lang=json,strict*/ "{\"width\":210,\"height\":105,\"anchor\":\"bottom_last_page\"}"
        : /*lang=json,strict*/ "{\"width\":210,\"height\":20,\"anchor\":\"bottom_every_page\"}";
}
