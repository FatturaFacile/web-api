// <copyright file="VendorRatingHintDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An improvement hint for the supplier.</summary>
/// <param name="Code">The hint.</param>
/// <param name="Kpi">The KPI concerned.</param>
/// <param name="Severity">info, medium, high or critical.</param>
/// <param name="Params">The values of the text.</param>
/// <param name="Message">The localized text.</param>
public sealed record VendorRatingHintDto(string Code, string? Kpi, string Severity, IReadOnlyDictionary<string, string?> Params, string Message);
