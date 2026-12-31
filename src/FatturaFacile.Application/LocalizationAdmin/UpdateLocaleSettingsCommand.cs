// <copyright file="UpdateLocaleSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Changes the localization settings of the company.</summary>
/// <param name="ActiveLocales">The active locales.</param>
/// <param name="DefaultLocale">The default locale.</param>
/// <param name="NumberFormat">The number override.</param>
/// <param name="DateFormat">The date override.</param>
public sealed record UpdateLocaleSettingsCommand(
    IReadOnlyList<string>? ActiveLocales,
    string? DefaultLocale,
    NumberFormatSettings? NumberFormat,
    string? DateFormat) : IRequest<LocaleSettingsDto>;
