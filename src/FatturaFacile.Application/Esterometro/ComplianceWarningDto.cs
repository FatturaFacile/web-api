// <copyright file="ComplianceWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>A warning of the classification of a supplier invoice.</summary>
/// <param name="Code">The stable code.</param>
/// <param name="Severity">The severity: "info" or "warning".</param>
/// <param name="Message">The translated message.</param>
public sealed record ComplianceWarningDto(string Code, string Severity, string Message);
