// <copyright file="IndicatorAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The alert of a crisis indicator.</summary>
/// <param name="Code">The ratio.</param>
/// <param name="Status">warning or critical.</param>
/// <param name="Message">The text.</param>
public sealed record IndicatorAlertDto(string Code, string Status, string Message);
