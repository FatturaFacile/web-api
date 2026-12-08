// <copyright file="SuisseTaxSchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// SuisseTax VAT declaration (eCH-0217 v2) against the schema of the Swiss VAT feature.
/// </summary>
public sealed class SuisseTaxSchemaCheck : IXmlSchemaCheck
{
    /// <inheritdoc/>
    public string Schema => "suissetax";

    /// <inheritdoc/>
    public string Version => "eCH-0217 v2.0";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml) =>
        XmlSchemaFiles.TryLoad(xml) is null ? [XmlSchemaFiles.Malformed] : SuisseTaxXsdValidator.ValidateSchema(xml);
}
