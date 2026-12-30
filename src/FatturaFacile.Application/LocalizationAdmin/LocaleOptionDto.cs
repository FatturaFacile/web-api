// <copyright file="LocaleOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A locale a company can pick.</summary>
/// <param name="Code">The code.</param>
/// <param name="Language">The language.</param>
/// <param name="Region">The region.</param>
/// <param name="Currency">The usual currency.</param>
/// <param name="NgZorroLocale">The NG-ZORRO locale pack.</param>
public sealed record LocaleOptionDto(string Code, string Language, string? Region, string Currency, string NgZorroLocale);
