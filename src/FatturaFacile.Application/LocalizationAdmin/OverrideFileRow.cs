// <copyright file="OverrideFileRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A row of an export file.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="Key">The key.</param>
/// <param name="Module">The module.</param>
/// <param name="Source">The system text.</param>
/// <param name="Target">The company text.</param>
public sealed record OverrideFileRow(string Locale, string Key, string Module, string Source, string Target);
