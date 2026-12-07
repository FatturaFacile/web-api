// <copyright file="SwissVatXmlDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The eCH-0217 document of a return with the outcome of its validation.
/// </summary>
/// <param name="Xml">The XML document.</param>
/// <param name="Validation">The outcome of the schema, UID and quadratura validation.</param>
/// <param name="Quadratura">The quadratura report.</param>
public sealed record SwissVatXmlDocument(string Xml, SuisseTaxValidationResultDto Validation, QuadraturaReportDto Quadratura);
