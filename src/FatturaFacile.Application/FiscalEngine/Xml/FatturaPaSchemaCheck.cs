// <copyright file="FatturaPaSchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Xml;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// FatturaPA (FPR12, FPA12, FSM10) against the official schema of the SDI feature.
/// </summary>
public sealed class FatturaPaSchemaCheck : IXmlSchemaCheck
{
    /// <inheritdoc/>
    public string Schema => "fatturapa";

    /// <inheritdoc/>
    public string Version => "FatturaPA 1.2.3";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml) => FatturaPaSchemaValidator.Errors(xml);
}
