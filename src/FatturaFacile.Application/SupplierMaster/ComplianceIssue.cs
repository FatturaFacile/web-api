// <copyright file="ComplianceIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A reason why a supplier fails a check.</summary>
/// <param name="Code">The reason code.</param>
/// <param name="DocumentType">The certificate type, when the reason is a certificate.</param>
/// <param name="Severity">warn or block; absent in the certification list.</param>
public sealed record ComplianceIssue(
    string Code,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? DocumentType = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Severity = null);
