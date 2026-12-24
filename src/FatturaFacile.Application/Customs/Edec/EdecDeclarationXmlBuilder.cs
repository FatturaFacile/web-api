// <copyright file="EdecDeclarationXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Edec;

/// <summary>
/// Builds the goodsDeclarations message of the e-dec schema v4.0. Only fields the application holds are written; the
/// numeric codes are the ones the user chose, never a default.
/// </summary>
public static class EdecDeclarationXmlBuilder
{
    private const string SchemaVersion = "4.0";
    private const int FirstTransmission = 1;

#pragma warning disable S5332 // An XML namespace is an identifier, not a network endpoint.
    private static readonly XNamespace Ns = "http://www.e-dec.ch/xml/schema/edec/v4";
#pragma warning restore S5332

    /// <summary>Builds the message of an import or export declaration.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="settings">The settings with the declarant.</param>
    /// <param name="consignor">The consignor.</param>
    /// <param name="importer">The importer.</param>
    /// <param name="consignee">The consignee.</param>
    /// <returns>The XML text.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The declaration is a transit.</exception>
    public static string Build(
        CustomsDeclaration declaration,
        IReadOnlyList<CustomsDeclarationItem> lines,
        CustomsSettings settings,
        CustomsParty? consignor,
        CustomsParty? importer,
        CustomsParty? consignee)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(settings);
        var serviceType = CustomsDeclarationTypes.EdecServiceType(declaration.DeclarationType)
            ?? throw CustomsErrors.NoEdecMessageForTransit();

        var containers = CustomsJson.Read<string>(declaration.ContainerNumbers).Select(c => new XElement(Ns + "container", Text("containerNumber", c)));
        var transport = new XElement(
            Ns + "transportMeans",
            Text("transportMode", declaration.TransportMode),
            Text("transportationType", declaration.TransportationType),
            Text("transportationCountry", declaration.TransportationCountry),
            Text("transportationNumber", declaration.TransportationNumber));
        var node = new XElement(
            Ns + "goodsDeclaration",
            Text("serviceType", serviceType),
            Text("traderDeclarationNumber", declaration.TraderDeclarationNumber),
            Text("traderReference", declaration.TraderReference),
            Text("clearanceLocation", declaration.ClearanceLocation),
            Text("declarationTime", declaration.DeclarationTime),
            Text("declarationType", declaration.DeclarationKind),
            Text("correctionCode", FirstTransmission),
            Text("language", declaration.Language),
            Text("customsOfficeNumber", declaration.CustomsOfficeNumber),
            Text("dispatchCountry", declaration.DispatchCountry),
            Text("deliveryDestination", declaration.DestinationCountry),
            transport,
            Text("transportInContainer", Flag(declaration.TransportInContainer)),
            containers,
            Address("consignor", consignor),
            Address("importer", importer),
            Address("consignee", consignee),
            new XElement(
                Ns + "declarant",
                Text("traderIdentificationNumber", settings.TraderIdentificationNumber),
                Text("declarantNumber", settings.DeclarantNumber),
                Text("name", settings.DeclarantName),
                Text("street", settings.DeclarantStreet),
                Text("postalCode", settings.DeclarantPostalCode),
                Text("city", settings.DeclarantCity),
                Text("country", settings.DeclarantCountry)),
            new XElement(
                Ns + "business",
                Text("incoterms", declaration.Incoterms),
                Text("customsAccount", settings.CustomsAccount),
                Text("VATAccount", settings.VatAccount),
                Text("VATNumber", settings.VatNumber),
                Text("invoiceCurrencyType", declaration.InvoiceCurrencyType)),
            lines.Select(Item));

        var document = new XDocument(new XElement(Ns + "goodsDeclarations", new XAttribute("schemaVersion", SchemaVersion), node));
        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true }))
        {
            document.Save(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static XElement Item(CustomsDeclarationItem line) => new(
        Ns + "goodsItem",
        Text("traderItemID", line.TraderItemId ?? line.LineNumber.ToString(CultureInfo.InvariantCulture)),
        Text("description", line.Description),
        Text("commodityCode", line.CommodityCode),
        Text("statisticalCode", line.StatisticalCode),
        Text("grossMass", Number(line.GrossMass, "0.000")),
        Text("netMass", Number(line.NetMass, "0.000")),
        Text("additionalUnit", line.AdditionalUnit is { } unit ? Number(unit, "0.0") : null),
        Text("permitObligation", line.PermitObligation),
        Text("nonCustomsLawObligation", line.NonCustomsLawObligation),
        new XElement(
            Ns + "statistic",
            Text("customsClearanceType", line.CustomsClearanceType),
            Text("commercialGood", line.CommercialGood),
            Text("statisticalValue", WholeFrancs(line.StatisticalValue)),
            Text("repair", Flag(line.IsRepair))),
        Origin(line),
        Packaging(line),
        CustomsJson.Read<CustomsProducedDocument>(line.ProducedDocuments).Select(d => new XElement(
            Ns + "producedDocument",
            Text("documentType", d.DocumentType),
            Text("documentReferenceNumber", d.Reference),
            Text("issueDate", d.IssueDate))),
        new XElement(
            Ns + "valuation",
            Text("rate", line.DutyRate is { } rate ? Number(rate, "0.00") : null),
            Text("VATValue", line.VatValue is { } vat ? WholeFrancs(vat) : null),
            Text("VATCode", line.VatCode)));

    private static XElement? Origin(CustomsDeclarationItem line) => line.OriginCountry is null
        ? null
        : new XElement(Ns + "origin", Text("originCountry", line.OriginCountry), Text("preference", Flag(line.Preference)));

    private static XElement? Packaging(CustomsDeclarationItem line) => line.PackagingType is null
        ? null
        : new XElement(
            Ns + "packaging",
            Text("packagingType", line.PackagingType),
            Text("quantity", line.PackageQuantity),
            Text("packagingReferenceNumber", line.PackagingReference));

    private static XElement? Address(string name, CustomsParty? party) => party is null
        ? null
        : new XElement(
            Ns + name,
            Text("name", party.Name),
            Text("street", party.Street),
            Text("postalCode", party.PostalCode),
            Text("city", party.City),
            Text("country", party.Country));

    private static int Flag(bool value) => value ? 1 : 0;

    private static string Number(decimal value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

    /// <summary>The schema takes these values as integers; half a franc goes up.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The whole francs.</returns>
    private static string WholeFrancs(decimal amount) => Number(Math.Floor(amount + 0.5m), "0");

    /// <summary>A field without a value is left out: the schema tells whether it may be.</summary>
    /// <param name="name">The element name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The element, or nothing.</returns>
    private static XElement? Text(string name, object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        return string.IsNullOrEmpty(text) ? null : new XElement(Ns + name, string.Concat(text.Where(XmlConvert.IsXmlChar)));
    }
}
