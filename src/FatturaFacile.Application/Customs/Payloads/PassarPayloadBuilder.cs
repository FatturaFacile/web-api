// <copyright file="PassarPayloadBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Payloads;

/// <summary>
/// Builds the XML payload of the Passar sandbox channel. It is not validated against a BAZG schema: it is for inspection
/// and for the sandbox only.
/// </summary>
public static class PassarPayloadBuilder
{
    private static readonly XNamespace Ns = "urn:fattura-facile:sandbox:passar:1";

    /// <summary>Builds the payload.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="settings">The settings of the company.</param>
    /// <returns>The XML.</returns>
    public static string Build(CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem> lines, CustomsSettings settings)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(settings);
        var header = new XElement(
            Ns + "header",
            Text("direction", declaration.DeclarationType),
            Text("traderDeclarationNumber", declaration.TraderDeclarationNumber),
            Text("traderReference", declaration.TraderReference),
            Text("transitDocument", declaration.TransitDocumentType),
            Text("customsOffice", declaration.CustomsOfficeNumber),
            Text("borderCrossing", declaration.BorderCrossing),
            Text("incoterms", declaration.Incoterms),
            Text("dispatchCountry", declaration.DispatchCountry),
            Text("destinationCountry", declaration.DestinationCountry),
            Text("declarantNumber", settings.DeclarantNumber?.ToString(CultureInfo.InvariantCulture)),
            Text("traderIdentificationNumber", settings.TraderIdentificationNumber),
            Text("totalGrossMass", Number(declaration.TotalGrossMass)),
            Text("totalNetMass", Number(declaration.TotalNetMass)),
            Text("totalStatisticalValue", Number(declaration.TotalStatisticalValue)));
        var items = lines.Select(line => new XElement(
            Ns + "goodsItem",
            new XAttribute("number", line.LineNumber),
            Text("description", line.Description),
            Text("tariffNumber", line.CommodityCode),
            Text("originCountry", line.OriginCountry),
            Text("preference", line.Preference ? "1" : "0"),
            Text("grossMass", Number(line.GrossMass)),
            Text("netMass", Number(line.NetMass)),
            Text("statisticalValue", Number(line.StatisticalValue))));
        return new XElement(Ns + "passarDeclaration", header, items).ToString();
    }

    private static string Number(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    private static XElement? Text(string name, string? value) => string.IsNullOrEmpty(value) ? null : new XElement(Ns + name, value);
}
