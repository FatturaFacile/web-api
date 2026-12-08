// <copyright file="LipeSchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Taxation;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// LIPE quarterly VAT communication against the IVP18 structural profile of the ledger.
/// </summary>
public sealed class LipeSchemaCheck : IXmlSchemaCheck
{
    private static readonly XName Root = XName.Get("Fornitura", "urn:www.agenziaentrate.gov.it:specificheTecniche:sco:ivp");

    /// <inheritdoc/>
    public string Schema => "lipe";

    /// <inheritdoc/>
    public string Version => "IVP18";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml)
    {
        if (XmlSchemaFiles.TryLoad(xml)?.Root is not { } root)
        {
            return [XmlSchemaFiles.Malformed];
        }

        // The profile only declares this root: any other one would pass unchecked.
        return root.Name == Root
            ? LipeXsdValidator.Validate(Encoding.UTF8.GetBytes(xml))
            : [$"The element {root.Name.LocalName} is not declared by the LIPE schema."];
    }
}
