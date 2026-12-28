// <copyright file="TranslationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>One text of the dictionary in one locale.</summary>
/// <param name="Key">The key, "group.key".</param>
/// <param name="Group">The group.</param>
/// <param name="Value">The effective text, possibly from a fallback locale.</param>
/// <param name="Origin">"tenant", "system" or "builtin".</param>
/// <param name="IsMissing">No text exists in the locale or its language.</param>
/// <param name="IsOverridden">The company changed the text in this locale.</param>
/// <param name="IsLocked">The text is statutory and cannot be changed.</param>
/// <param name="IsDeprecated">The key is deprecated.</param>
public sealed record TranslationRowDto(string Key, string Group, string Value, string Origin, bool IsMissing, bool IsOverridden, bool IsLocked, bool IsDeprecated);
