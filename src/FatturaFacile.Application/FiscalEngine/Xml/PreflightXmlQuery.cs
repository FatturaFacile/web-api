// <copyright file="PreflightXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Checks a document against its schema without signing or sending it.
/// </summary>
/// <param name="Xml">The document.</param>
/// <param name="Schema">The schema identifier; detected from the document when absent.</param>
public sealed record PreflightXmlQuery(string? Xml, string? Schema) : IQuery<XmlPreflightReportDto>;
