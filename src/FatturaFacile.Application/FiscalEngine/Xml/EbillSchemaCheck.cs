// <copyright file="EbillSchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Payload;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Swiss eBill invoice payload against the validator of the eBill feature.
/// </summary>
public sealed class EbillSchemaCheck : IXmlSchemaCheck
{
    /// <inheritdoc/>
    public string Schema => "ebill";

    /// <inheritdoc/>
    public string Version => "swiss-ebill-invoice v1";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml) =>
        [.. EbillPayloadValidator.Violations(xml).Select(v => string.IsNullOrEmpty(v.Field) ? v.Code : v.Field)];
}
