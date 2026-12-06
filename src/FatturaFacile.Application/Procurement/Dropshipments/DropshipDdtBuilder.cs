// <copyright file="DropshipDdtBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Builds the content of the custom transport document (DDT) of a dropshipment: the header of our company, the supplier as
/// origin and the customer as destination (Laravel "DropshipmentService::issueDdt"). The street, postal code and city of the
/// sender come from the company preferences of the tenant, which are not ported (they are written empty).
/// </summary>
public static class DropshipDdtBuilder
{
    /// <summary>
    /// The document type written in the payload.
    /// </summary>
    public const string DocumentType = "dropship_ddt";

    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>
    /// Builds the payload.
    /// </summary>
    /// <param name="source">What the document is built from.</param>
    /// <param name="details">The transport details.</param>
    /// <returns>The payload as JSON.</returns>
    public static string Build(DropshipDdtSource source, DropshipTransportInput details)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(details);
        var order = source.Order;
        var dropship = source.Dropship;
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["document_type"] = DocumentType,
            ["number"] = source.Number,
            ["issued_on"] = source.IssuedOn.ToString(DayFormat, CultureInfo.InvariantCulture),
            ["sender"] = SenderOf(source.Tenant),
            ["origin"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["supplier_id"] = order.SupplierId,
                ["supplier_name"] = source.Supplier?.CompanyName,
                ["purchase_order"] = order.PoNumber ?? order.OrderNumber,
                ["supplier_confirmation_number"] = order.SupplierConfirmationNumber,
                ["supplier_shipment_reference"] = dropship.SupplierShipmentReference,
            },
            ["destination"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["name"] = dropship.RecipientName,
                ["street"] = (dropship.RecipientStreet + " " + dropship.RecipientHouseNumber).Trim(),
                ["postal_code"] = dropship.RecipientPostalCode,
                ["city"] = dropship.RecipientCity,
                ["region"] = dropship.RecipientRegion,
                ["country_code"] = dropship.RecipientCountryCode,
                ["phone"] = dropship.RecipientPhone,
                ["delivery_notes"] = dropship.DeliveryNotes,
            },
            ["sales_order_id"] = dropship.SalesOrderId,
            ["transport"] = TransportOf(details),
            ["lines"] = source.Lines.OrderBy(l => l.LineNumber).Select(LineOf).ToList(),
        };
        return JsonSerializer.Serialize(payload);
    }

    private static string? SenderName(Tenant? tenant) => tenant switch
    {
        null => null,
        _ when string.IsNullOrWhiteSpace(tenant.LegalName) => tenant.Name,
        _ => tenant.LegalName,
    };

    private static Dictionary<string, object?> SenderOf(Tenant? tenant) => new(StringComparer.Ordinal)
    {
        ["name"] = SenderName(tenant),
        ["vat_number"] = tenant?.VatNumber,
        ["fiscal_code"] = tenant?.FiscalCode,
        ["street"] = string.Empty,
        ["postal_code"] = null,
        ["city"] = null,
        ["country_code"] = tenant?.Country,
    };

    private static Dictionary<string, object?> TransportOf(DropshipTransportInput details)
    {
        var map = new Dictionary<string, object?>(StringComparer.Ordinal);
        AddIfPresent(map, "carrier", details.Carrier);
        AddIfPresent(map, "tracking_number", details.TrackingNumber);
        AddIfPresent(map, "packages", details.Packages);
        AddIfPresent(map, "gross_weight", details.GrossWeight);
        AddIfPresent(map, "transport_by", details.TransportBy);
        AddIfPresent(map, "shipment_date", details.ShipmentDate?.ToString(DayFormat, CultureInfo.InvariantCulture));
        return map;
    }

    private static void AddIfPresent(Dictionary<string, object?> map, string key, object? value)
    {
        if (value is not null)
        {
            map[key] = value;
        }
    }

    private static Dictionary<string, object?> LineOf(PurchaseOrderLine row) => new(StringComparer.Ordinal)
    {
        ["line_number"] = row.LineNumber,
        ["description"] = row.Description,
        ["quantity"] = ProcurementDecimal.Text(row.QuantityOrdered, 4),
        ["uom"] = row.Uom,
        ["quantity_base"] = ProcurementDecimal.Text(row.QuantityBaseOrdered, 4),
        ["base_uom"] = row.BaseUom,
    };
}
