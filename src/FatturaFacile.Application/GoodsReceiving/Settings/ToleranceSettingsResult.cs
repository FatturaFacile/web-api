// <copyright file="ToleranceSettingsResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// The tolerance settings with the company default in force.
/// </summary>
/// <param name="Items">The settings, by scope.</param>
/// <param name="EffectiveTenantDefault">The company default in force.</param>
public sealed record ToleranceSettingsResult(IReadOnlyList<ToleranceSettingDto> Items, EffectiveToleranceDto EffectiveTenantDefault);
