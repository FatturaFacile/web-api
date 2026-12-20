// <copyright file="DeliveryNoteTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>
/// The A4 Italian delivery note (DPR 472/1996): the cause of the transport, the appearance of the goods, the packages, the gross and net weight, the
/// start of the transport, the carriage terms and the carrier, and the carrier, driver and recipient signature boxes on the last page.
/// </summary>
public static class DeliveryNoteTemplate
{
    private const double TableLimit = 250d;
    private const double ContentLimit = 287d;

    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build()
    {
        List<JsonObject> elements = [.. PrintSystemHeader.Blocks(withCustomerIds: false)];
        elements.Add(Text("recipient_caption", new PrintArea(120d, 40d, 75d, 4d), "{{Caption.Recipient}}", 7d, bold: true));
        elements.Add(Text("title", new PrintArea(15d, 72d, 180d, 9d), "{{Caption.DeliveryNote}} {{Document.Number}}", 14d, bold: true));
        elements.Add(Text("transport_left", new PrintArea(15d, 84d, 90d, 20d), "{{Caption.TransportReason}}: {{Transport.Reason}}\n{{Caption.GoodsAppearance}}: {{Transport.GoodsAppearance}}\n{{Caption.PackagesCount}}: {{Transport.PackagesCount}}\n{{Caption.Port}}: {{Transport.Port}}", 9d));
        elements.Add(Text("transport_right", new PrintArea(110d, 84d, 85d, 20d), "{{Caption.GrossWeight}}: {{Transport.GrossWeight}}\n{{Caption.NetWeight}}: {{Transport.NetWeight}}\n{{Caption.StartDateTime}}: {{Transport.StartDateTime}}\n{{Caption.Carrier}}: {{Transport.Carrier}} {{Transport.LicensePlate}}", 9d));
        elements.Add(Text("destination", new PrintArea(15d, 106d, 180d, 10d), "{{Caption.ShipTo}}: {{Transport.DestinationAddress}}", 9d));
        elements.Add(Table(
            "lines",
            new PrintArea(15d, 120d, 180d, TableLimit - 120d),
            9d,
            ContentLimit - TableLimit,
            ("Line.Position", "{{Caption.Position}}", 12d),
            ("Line.Description", "{{Caption.Description}}", 110d),
            ("Line.Quantity", "{{Caption.Quantity}}", 28d),
            ("Line.Unit", "{{Caption.Unit}}", 30d)));
        elements.Add(Signature("signature_carrier", new PrintArea(15d, 255d, 56d, 25d), "carrier", "{{Caption.Carrier}}").OnLastPage());
        elements.Add(Signature("signature_driver", new PrintArea(77d, 255d, 56d, 25d), "driver", "{{Caption.Driver}}").OnLastPage());
        elements.Add(Signature("signature_recipient", new PrintArea(139d, 255d, 56d, 25d), "recipient", "{{Caption.Recipient}}").OnLastPage());
        return new PrintSystemTemplateDefinition(
            PrintSystemTemplateCatalog.DeliveryNoteIt,
            PrintDocumentTypes.DeliveryNoteDdt,
            PrintPageSizes.A4,
            PrintOrientations.Portrait,
            CustomWidthMm: null,
            CustomHeightMm: null,
            Layout([.. elements]),
            []);
    }
}
