// <copyright file="ItalianVatAnnualExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The outcome of the export: the summary for the JSON format, a file otherwise.
/// </summary>
/// <param name="Summary">The summary (JSON format).</param>
/// <param name="File">The file (XML and PDF formats).</param>
public sealed record ItalianVatAnnualExport(ItalianVatAnnualSummary? Summary, ItalianVatExportFile? File);
