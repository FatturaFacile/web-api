// <copyright file="XmlPreflightReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// The outcome of a preventive schema check.
/// </summary>
/// <param name="Schema">The schema identifier.</param>
/// <param name="Version">The schema version.</param>
/// <param name="Checked">Whether the check ran (a disabled schema is not checked).</param>
/// <param name="Valid">Whether no violation was found.</param>
/// <param name="Errors">The violations.</param>
public sealed record XmlPreflightReportDto(string Schema, string Version, bool Checked, bool Valid, IReadOnlyList<string> Errors);
