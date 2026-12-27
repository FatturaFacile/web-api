// <copyright file="TranslationImportRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>One text of an imported sheet.</summary>
/// <param name="Row">The sheet row.</param>
/// <param name="Key">The key.</param>
/// <param name="Locale">The locale.</param>
/// <param name="Action">"create", "update", "unchanged", "rejected" or "blocked".</param>
/// <param name="OldValue">The current text.</param>
/// <param name="NewValue">The text of the sheet.</param>
/// <param name="Error">Why the text is refused.</param>
public sealed record TranslationImportRowDto(int Row, string Key, string Locale, string Action, string? OldValue, string NewValue, string? Error);
