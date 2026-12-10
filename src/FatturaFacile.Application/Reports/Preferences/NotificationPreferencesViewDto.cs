// <copyright file="NotificationPreferencesViewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.TenantSettings;

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// The preferences of the signed-in user with the company defaults and the choices of the form.
/// </summary>
/// <param name="Preference">The preferences of the user.</param>
/// <param name="TenantSettings">The settings of the company.</param>
/// <param name="AvailableModules">Every section a report can contain.</param>
/// <param name="SupportedLanguages">Every language a report can be written in.</param>
/// <param name="Frequencies">Every frequency.</param>
public sealed record NotificationPreferencesViewDto(
    NotificationPreferenceDto Preference,
    TenantReportSettingDto TenantSettings,
    IReadOnlyList<string> AvailableModules,
    IReadOnlyList<string> SupportedLanguages,
    IReadOnlyList<string> Frequencies);
