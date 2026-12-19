// <copyright file="SwissQrBillComplianceStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// Swiss Implementation Guidelines for the QR-bill (SIX): the payment part is 210 x 105 mm at the bottom of the last page, split into the receipt
/// (62 x 105 mm, left) and the payment section (148 x 105 mm, right); the Swiss QR code is 46 x 46 mm with a 7 x 7 mm Swiss cross; the typography is
/// Liberation Sans, Arial or Helvetica (title 11 pt bold, headings 6-8 pt bold, values 8-10 pt, at least 6 pt in the receipt and 8 pt in the payment
/// section); the mandatory fields are present. No other element may intrude into the bottom 105 mm.
/// </summary>
public sealed class SwissQrBillComplianceStrategy : IPrintLayoutComplianceStrategy
{
    private const double Tolerance = 0.01;
    private const double ReceiptWidth = 62d;
    private const double PaymentWidth = 148d;
    private const double QrSize = 46d;
    private const double CrossSize = 7d;
    private const double TitlePt = 11d;

    private static readonly string[] RequiredFields = ["account", "reference", "additional_information", "payable_by", "currency", "amount"];
    private static readonly string[] ReferenceTypes = ["QRR", "SCOR", "NON"];

    /// <inheritdoc/>
    public string Name => "ch_six_qr_bill_style_guide";

    /// <inheritdoc/>
    public bool Supports(PrintComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Zone(PrintZoneTypes.SwissQrBill) is not null;
    }

    /// <inheritdoc/>
    public IReadOnlyList<PrintLayoutViolation> Check(PrintComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        const string zone = PrintZoneTypes.SwissQrBill;
        if (context.Zone(zone) is not { } spec)
        {
            return [];
        }

        if (!context.Page.IsPortraitA4)
        {
            return [PrintLayoutViolation.ErrorInZone("qr_bill_requires_a4_portrait", zone, ("width", context.Page.Width), ("height", context.Page.Height))];
        }

        var violations = new List<PrintLayoutViolation>();
        var limit = context.Page.Height - PrintZoneTypes.QrBillHeightMm;
        var bills = PrintLayoutWalker.OfType(context.Layout, "swiss_qr_bill");
        if (bills.Count == 0)
        {
            violations.Add(PrintLayoutViolation.ErrorInZone("qr_bill_element_missing", zone));
        }
        else if (bills.Count > 1)
        {
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_element_duplicate", bills[1].Id, zone, ("count", bills.Count)));
        }

        foreach (var bill in bills)
        {
            violations.AddRange(CheckBill(bill, limit, zone, spec));
        }

        violations.AddRange(CheckIntrusions(context, limit, zone));
        return violations;
    }

    private static bool Differs(JsonElement? actual, double expected) =>
        actual is not { } value || PrintLayoutJson.Number(value) is not { } number || Math.Abs(number - expected) > Tolerance;

    private static bool MatchesFlag(JsonElement value, bool expected) =>
        value.ValueKind == JsonValueKind.True ? expected : value.ValueKind == JsonValueKind.False && !expected;

    private static JsonElement Section(JsonElement source, string name) =>
        PrintLayoutJson.Get(source, name) is { ValueKind: JsonValueKind.Object } value ? value : default;

    private static List<PrintLayoutViolation> CheckBill(PrintLayoutElement bill, double limit, string zone, PrintZoneSpec spec)
    {
        var id = bill.Id;
        var violations = new List<PrintLayoutViolation>();
        var x = PrintLayoutJson.GetNumber(bill.Raw, "x") ?? 0d;
        var y = PrintLayoutJson.GetNumber(bill.Raw, "y") ?? 0d;
        var width = bill.Width;
        var height = bill.Height;
        if (Math.Abs(x) > Tolerance || Math.Abs(y - limit) > Tolerance || Math.Abs(width - PrintZoneTypes.QrBillWidthMm) > Tolerance || Math.Abs(height - PrintZoneTypes.QrBillHeightMm) > Tolerance)
        {
            var geometry = PrintLayoutViolation.ErrorIn(
                "qr_bill_zone_geometry",
                id,
                zone,
                ("expected_x", 0),
                ("expected_y", limit),
                ("expected_width", PrintZoneTypes.QrBillWidthMm),
                ("expected_height", PrintZoneTypes.QrBillHeightMm));
            violations.Add(geometry.At(x, y, width, height, limit));
        }

        var config = Section(bill.Raw, "qr_bill");
        var receipt = Section(config, "receipt");
        var payment = Section(config, "payment");
        var qr = Section(config, "qr");
        if (Differs(PrintLayoutJson.Get(receipt, "width"), ReceiptWidth) || Differs(PrintLayoutJson.Get(receipt, "height"), PrintZoneTypes.QrBillHeightMm))
        {
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_receipt_dimensions", id, zone, ("expected_width", ReceiptWidth), ("expected_height", PrintZoneTypes.QrBillHeightMm)));
        }

        if (Differs(PrintLayoutJson.Get(payment, "width"), PaymentWidth) || Differs(PrintLayoutJson.Get(payment, "height"), PrintZoneTypes.QrBillHeightMm))
        {
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_payment_dimensions", id, zone, ("expected_width", PaymentWidth), ("expected_height", PrintZoneTypes.QrBillHeightMm)));
        }

        if (Differs(PrintLayoutJson.Get(qr, "size"), QrSize))
        {
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_qr_size", id, zone, ("expected", QrSize), ("actual", PrintLayoutJson.GetText(qr, "size"))));
        }

        if (Differs(PrintLayoutJson.Get(qr, "cross"), CrossSize))
        {
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_cross_size", id, zone, ("expected", CrossSize), ("actual", PrintLayoutJson.GetText(qr, "cross"))));
        }

        violations.AddRange(CheckTypography(config, id, zone, spec.EnforcedFont));
        var fields = PrintLayoutJson.Get(config, "fields") is { } list
            ? PrintLayoutJson.Items(list).Where(item => item.ValueKind == JsonValueKind.String).Select(item => item.GetString()).ToList()
            : [];
        violations.AddRange(RequiredFields.Where(required => !fields.Contains(required, StringComparer.Ordinal))
            .Select(required => PrintLayoutViolation.ErrorIn("qr_bill_field_missing", id, zone, ("field", required))));
        if (PrintLayoutJson.Get(config, "reference_type") is { } reference && !(reference.ValueKind == JsonValueKind.String && ReferenceTypes.Contains(reference.GetString(), StringComparer.Ordinal)))
        {
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_reference_type", id, zone, ("type", PrintLayoutJson.Text(reference))));
        }

        if (PrintLayoutJson.Get(config, "perforation_scissors_line") is { } scissors && !MatchesFlag(scissors, spec.PerforationScissorsLine))
        {
            violations.Add(PrintLayoutViolation.WarningIn("qr_bill_perforation_mismatch", id, zone));
        }

        return violations;
    }

    private static List<PrintLayoutViolation> CheckTypography(JsonElement config, string id, string zone, string enforcedFont)
    {
        var violations = new List<PrintLayoutViolation>();
        var font = PrintLayoutJson.Get(config, "font_family") is { } declared ? PrintLayoutJson.Text(declared) : enforcedFont;
        var fonts = PrintZoneTypes.Fonts;
        if (!fonts.Contains(font, StringComparer.Ordinal) || !fonts.Contains(enforcedFont, StringComparer.Ordinal))
        {
            var shown = fonts.Contains(font, StringComparer.Ordinal) ? enforcedFont : font;
            violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_font_not_allowed", id, zone, ("font", shown), ("allowed", string.Join(", ", fonts))));
        }

        var sizes = new (string Key, double Min, double Max, double Floor)[]
        {
            ("title_pt", TitlePt, TitlePt, 11d),
            ("receipt_heading_pt", 6d, 8d, 6d),
            ("receipt_value_pt", 8d, 10d, 6d),
            ("payment_heading_pt", 6d, 8d, 8d),
            ("payment_value_pt", 8d, 10d, 8d),
        };
        foreach (var (key, min, max, floor) in sizes)
        {
            if (PrintLayoutJson.Get(config, key) is not { } value)
            {
                continue;
            }

            var lowest = Math.Max(min, floor);
            if (PrintLayoutJson.Number(value) is not { } number || number < lowest - Tolerance || number > max + Tolerance)
            {
                violations.Add(PrintLayoutViolation.ErrorIn("qr_bill_font_size", id, zone, ("field", key), ("min", lowest), ("max", max), ("actual", PrintLayoutJson.Text(value))));
            }
        }

        return violations;
    }

    private static IEnumerable<PrintLayoutViolation> CheckIntrusions(PrintComplianceContext context, double limit, string zone)
    {
        foreach (var element in context.Elements())
        {
            if (string.Equals(element.Type, "swiss_qr_bill", StringComparison.Ordinal))
            {
                continue;
            }

            if (element.AbsoluteY + element.Height > limit + Tolerance)
            {
                yield return PrintLayoutViolation.ErrorIn("element_intrudes_qr_zone", element.Id, zone, ("limit", limit))
                    .At(element.AbsoluteX, element.AbsoluteY, element.Width, element.Height, limit);
            }
        }
    }
}
