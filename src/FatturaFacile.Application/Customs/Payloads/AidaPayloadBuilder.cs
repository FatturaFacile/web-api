// <copyright file="AidaPayloadBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Payloads;

/// <summary>
/// Builds the JSON payload of the AIDA sandbox channel, keyed on the boxes of the single administrative document. It is
/// not validated against an ADM schema and is never transmitted.
/// </summary>
public static class AidaPayloadBuilder
{
    /// <summary>The format marker of the payload.</summary>
    public const string Format = "fattura-facile/aida-sandbox/1";

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Builds the payload.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="settings">The settings of the company.</param>
    /// <param name="consignor">The consignor, if any.</param>
    /// <param name="consignee">The consignee, if any.</param>
    /// <returns>The JSON.</returns>
    public static string Build(
        CustomsDeclaration declaration,
        IReadOnlyList<CustomsDeclarationItem> lines,
        CustomsSettings settings,
        CustomsParty? consignor,
        CustomsParty? consignee)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(settings);
        var flow = declaration.DeclarationType switch
        {
            CustomsDeclarationTypes.Export => "EX",
            CustomsDeclarationTypes.Import => "IM",
            _ => "T",
        };
        var items = new JsonArray([.. lines.Select(Line)]);
        var payload = new JsonObject
        {
            ["format"] = Format,
            ["box_1_declaration"] = new JsonObject { ["flow"] = flow, ["transit_document"] = declaration.TransitDocumentType },
            ["box_2_consignor"] = Party(consignor),
            ["box_8_consignee"] = Party(consignee),
            ["box_14_declarant"] = new JsonObject { ["name"] = settings.DeclarantName, ["identification"] = settings.TraderIdentificationNumber },
            ["box_15_dispatch_country"] = declaration.DispatchCountry,
            ["box_17_destination_country"] = declaration.DestinationCountry,
            ["box_18_transport"] = new JsonObject { ["mode"] = declaration.TransportMode, ["identity"] = declaration.TransportationNumber },
            ["box_20_incoterms"] = declaration.Incoterms,
            ["box_29_office"] = declaration.CustomsOfficeNumber,
            ["box_5_item_count"] = lines.Count,
            ["box_6_package_count"] = declaration.TotalPackages,
            ["box_35_total_gross_mass"] = declaration.TotalGrossMass,
            ["box_38_total_net_mass"] = declaration.TotalNetMass,
            ["box_22_total_value"] = declaration.TotalStatisticalValue,
            ["local_reference"] = declaration.TraderReference ?? declaration.TraderDeclarationNumber,
            ["items"] = items,
        };
        return payload.ToJsonString(Options);
    }

    private static JsonObject Party(CustomsParty? source) => new()
    {
        ["name"] = source?.Name,
        ["vat_number"] = source?.VatNumber,
        ["country"] = source?.Country,
    };

    private static JsonNode? Line(CustomsDeclarationItem item) => new JsonObject
    {
        ["box_32_item_number"] = item.LineNumber,
        ["box_31_description"] = item.Description,
        ["box_33_commodity_code"] = item.CommodityCode,
        ["box_34_origin_country"] = item.OriginCountry,
        ["box_35_gross_mass"] = item.GrossMass,
        ["box_38_net_mass"] = item.NetMass,
        ["box_36_preference"] = item.Preference,
        ["box_46_statistical_value"] = item.StatisticalValue,
        ["box_31_packages"] = new JsonObject { ["type"] = item.PackagingType, ["quantity"] = item.PackageQuantity },
    };
}
