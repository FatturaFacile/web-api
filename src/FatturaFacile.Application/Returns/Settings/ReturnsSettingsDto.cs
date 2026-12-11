// <copyright file="ReturnsSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// The return window and the reason codes of the company (Laravel "SettingsController::payload").
/// </summary>
/// <param name="ReturnWindowDays">The days after the date of the invoice (or order) a customer can still return goods.</param>
/// <param name="ReasonCodes">The reason codes, by code.</param>
public sealed record ReturnsSettingsDto(int ReturnWindowDays, IReadOnlyList<ReasonCodeDto> ReasonCodes);
