// <copyright file="ComplianceExportBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Siem;

/// <summary>The body of an inspection package request.</summary>
/// <param name="Jurisdiction">"IT" or "CH".</param>
/// <param name="From">The start.</param>
/// <param name="To">The end.</param>
/// <param name="AdministratorAccessOnly">Whether only administrator actions are listed (default).</param>
public sealed record ComplianceExportBody(
    string? Jurisdiction,
    string? From,
    string? To,
    [property: JsonPropertyName("administrator_access_only")] bool? AdministratorAccessOnly);
