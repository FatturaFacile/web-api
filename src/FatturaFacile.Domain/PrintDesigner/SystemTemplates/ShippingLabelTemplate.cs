// <copyright file="ShippingLabelTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>The 100 x 150 mm shipping label for a 203 dpi ZPL printer: item, quantity, ship-to address, Code 128 barcode and tracking QR code.</summary>
public static class ShippingLabelTemplate
{
    private const decimal WidthMm = 100m;
    private const decimal HeightMm = 150m;

    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build() => new(
        PrintSystemTemplateCatalog.ZplShippingLabel,
        PrintDocumentTypes.ZplLabel,
        PrintPageSizes.CustomLabel,
        PrintOrientations.Portrait,
        WidthMm,
        HeightMm,
        Layout(
            Text("description", new PrintArea(5d, 5d, 90d, 16d), "{{Label.Description}}", 14d, bold: true),
            Text("sku", new PrintArea(5d, 22d, 90d, 6d), "{{Caption.Sku}}: {{Label.Sku}}", 10d),
            Text("quantity", new PrintArea(5d, 29d, 90d, 6d), "{{Caption.Quantity}}: {{Label.Quantity}}", 10d),
            Divider("rule_top", 5d, 38d, 90d),
            Text("ship_to_caption", new PrintArea(5d, 41d, 90d, 5d), "{{Caption.ShipTo}}", 9d, bold: true),
            Text("ship_to_name", new PrintArea(5d, 47d, 90d, 8d), "{{Label.ShipToName}}", 14d, bold: true),
            Text("ship_to_address", new PrintArea(5d, 57d, 90d, 24d), "{{Label.ShipToAddress}}", 11d),
            Divider("rule_bottom", 5d, 84d, 90d),
            Barcode("barcode", new PrintArea(10d, 89d, 80d, 25d), "code128", "{{Label.Barcode}}"),
            Text("barcode_text", new PrintArea(5d, 115d, 90d, 5d), "{{Label.Barcode}}", 9d, align: "center"),
            Text("tracking", new PrintArea(5d, 126d, 60d, 12d), "{{Caption.Tracking}}: {{Label.TrackingCode}}", 9d),
            QrCode("tracking_qr", 70d, 122d, 25d, "{{Label.TrackingCode}}")),
        []);
}
