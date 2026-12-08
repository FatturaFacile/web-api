// <copyright file="EbillSoapMessages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.SwissEbill.Gateways;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// Builds and reads the SOAP envelopes of the ebInterface protocol.
/// </summary>
public static class EbillSoapMessages
{
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";

    private static readonly XNamespace Gateway = "urn:swiss-ebill:gateway:1";

    /// <summary>
    /// Builds the envelope of an operation; the credentials travel in the header.
    /// </summary>
    /// <param name="target">The issuer connection.</param>
    /// <param name="operation">The operation.</param>
    /// <param name="arguments">The arguments.</param>
    /// <param name="invoiceXml">The invoice payload, sent in Base64.</param>
    /// <returns>The XML.</returns>
    public static string Envelope(EbillGatewayTarget target, string operation, IReadOnlyDictionary<string, string> arguments, string? invoiceXml = null)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(arguments);
        var envelope = new XElement(
            Soap + "Envelope",
            new XAttribute(XNamespace.Xmlns + "soap", Soap.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "eb", Gateway.NamespaceName),
            new XElement(
                Soap + "Header",
                new XElement(
                    Gateway + "Auth",
                    new XElement(Gateway + "ClientId", target.ClientId ?? string.Empty),
                    new XElement(Gateway + "ClientSecret", target.ClientSecret))),
            new XElement(
                Soap + "Body",
                new XElement(Gateway + operation, arguments.Select(a => new XElement(a.Key, a.Value)), Invoice(invoiceXml))));
        return """<?xml version="1.0" encoding="UTF-8"?>""" + envelope.ToString(SaveOptions.DisableFormatting);
    }

    /// <summary>
    /// Reads the payload of an answer. Document type definitions are refused.
    /// </summary>
    /// <param name="xml">The answer.</param>
    /// <returns>The fields of the first element of the body; empty when the body carries none.</returns>
    /// <exception cref="EbillGatewayException">The answer is not XML.</exception>
    public static JsonObject Parse(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var payload = XDocument.Load(reader).Root?.Element(Soap + "Body")?.Elements().FirstOrDefault(e => e.Name.Namespace == Gateway);
            return payload is null ? [] : ToObject(payload);
        }
        catch (XmlException)
        {
            throw new EbillGatewayException("The gateway answered with an unreadable SOAP message.", 502, "invalid_response");
        }
    }

    private static XElement? Invoice(string? xml) =>
        xml is null ? null : new XElement("Invoice", new XAttribute("encoding", "base64"), Convert.ToBase64String(Encoding.UTF8.GetBytes(xml)));

    private static JsonObject ToObject(XElement element)
    {
        var result = new JsonObject();
        foreach (var group in element.Elements().GroupBy(child => child.Name.LocalName, StringComparer.Ordinal))
        {
            var values = group.Select(child => child.HasElements ? ToObject(child) : (JsonNode)JsonValue.Create(child.Value)).ToArray();
            result[group.Key] = values.Length == 1 ? values[0] : new JsonArray(values);
        }

        return result;
    }
}
