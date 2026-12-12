// <copyright file="ShipmentLabelRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Draws the carrier label of a shipment.
/// </summary>
public static class ShipmentLabelRenderer
{
    /// <summary>Renders the thermal printer label.</summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="heading">The carrier and service.</param>
    /// <returns>The ZPL.</returns>
    public static string Zpl(WmsShipment shipment, string heading)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(heading);
        var address = string.Join("\\&", new[] { shipment.RecipientAddress, $"{shipment.RecipientPostalCode} {shipment.RecipientCity}", shipment.DestinationCountry }.Select(Clean));
        return string.Join(
            '\n',
            "^XA",
            "^CI28",
            "^PW812",
            "^LL1218",
            $"^FO40,30^A0N,34,34^FD{Clean(heading)}^FS",
            $"^FO40,100^A0N,52,52^FD{Clean(shipment.RecipientName)}^FS",
            $"^FO40,170^A0N,36,36^FB730,4,6,L,0^FD{address}^FS",
            "^FO40,400^GB730,3,3^FS",
            $"^FO40,430^A0N,40,40^FD{Clean(shipment.ShipmentNumber)}^FS",
            $"^FO40,490^A0N,60,60^FD{Number(shipment.ParcelsCount)} + {Number(shipment.PalletsCount)} / {Weight(shipment.ChargeableWeightKg)} kg^FS",
            "^FO40,720^GB730,3,3^FS",
            "^BY3,3,220",
            $"^FO70,760^BCN,220,N,N,N,N^FD{Clean(shipment.TrackingNumber ?? string.Empty)}^FS",
            $"^FO70,1000^A0N,40,40^FD{Clean(shipment.TrackingNumber ?? string.Empty)}^FS",
            "^XZ");
    }

    /// <summary>Renders the PDF label.</summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="heading">The carrier and service.</param>
    /// <param name="texts">The captions.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] Pdf(WmsShipment shipment, string heading, ShipmentLabelTexts texts)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(texts);
        var content = new StringBuilder();
        const double y = LabelPdfDocument.PageHeight - 40;
        LabelPdfDocument.Text(content, 11, y, heading);
        LabelPdfDocument.Text(content, 20, y - 30, shipment.RecipientName);
        LabelPdfDocument.Text(content, 11, y - 50, shipment.RecipientAddress);
        LabelPdfDocument.Text(content, 11, y - 65, $"{shipment.RecipientPostalCode} {shipment.RecipientCity} {shipment.DestinationCountry}");
        LabelPdfDocument.Text(content, 11, y - 95, $"{shipment.ShipmentNumber} - {texts.Parcels}: {Number(shipment.ParcelsCount)} - {texts.Pallets}: {Number(shipment.PalletsCount)}");
        LabelPdfDocument.Text(content, 11, y - 110, $"{texts.ChargeableWeight}: {Weight(shipment.ChargeableWeightKg)} kg");
        LabelPdfDocument.Barcode(content, shipment.TrackingNumber ?? "0", 110, 70);
        LabelPdfDocument.Text(content, 14, 22, shipment.TrackingNumber ?? string.Empty);
        return LabelPdfDocument.Write(content.ToString());
    }

    private static string Clean(string value) => value.Replace('^', ' ').Replace('~', ' ').Replace('\n', ' ');

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Weight(decimal value) => value.ToString("0.000", CultureInfo.InvariantCulture);
}
