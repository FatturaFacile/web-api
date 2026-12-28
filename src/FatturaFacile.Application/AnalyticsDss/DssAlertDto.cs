// <copyright file="DssAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A strategic alert.</summary>
/// <param name="Code">The alert code.</param>
/// <param name="Severity">CRITICAL, WARNING or INFO.</param>
/// <param name="Metric">The offending metric.</param>
/// <param name="Value">The offending value.</param>
/// <param name="Threshold">The threshold.</param>
/// <param name="Context">What the alert is about.</param>
public sealed record DssAlertDto(string Code, string Severity, string Metric, decimal Value, decimal Threshold, IReadOnlyDictionary<string, object?> Context);
