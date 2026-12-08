// <copyright file="EbillProtocols.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The protocols a gateway is spoken to with.
/// </summary>
public static class EbillProtocols
{
    /// <summary>REST with JSON answers and an XML invoice body.</summary>
    public const string RestJsonXml = "rest_json_xml";

    /// <summary>SOAP with an ebInterface envelope.</summary>
    public const string SoapEbinterface = "soap_ebinterface";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [RestJsonXml, SoapEbinterface];
}
