// <copyright file="ItalianVatLipeContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The generated content of a LIPE communication.
/// </summary>
/// <param name="Status">The status: draft or validated.</param>
/// <param name="SettlementIdsJson">The settlements of the quarter, as a JSON array.</param>
/// <param name="TotalsJson">The totals of the quarter, as a JSON object.</param>
/// <param name="FileName">The file name.</param>
/// <param name="XmlContent">The exact content of the XML file.</param>
/// <param name="XsdErrorsJson">The schema and identifier errors, as a JSON array.</param>
public sealed record ItalianVatLipeContent(string Status, string SettlementIdsJson, string TotalsJson, string FileName, string XmlContent, string XsdErrorsJson);
