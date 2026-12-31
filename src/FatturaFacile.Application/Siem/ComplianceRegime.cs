// <copyright file="ComplianceRegime.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The rules of an inspection in a jurisdiction.</summary>
/// <param name="Jurisdiction">"IT" or "CH".</param>
/// <param name="Regulation">The regulation.</param>
/// <param name="MinimumRetentionMonths">The minimum retention of the access log.</param>
/// <param name="CoversPersonalDataJournal">Whether the personal data journal belongs to the package.</param>
public sealed record ComplianceRegime(string Jurisdiction, string Regulation, int MinimumRetentionMonths, bool CoversPersonalDataJournal);
