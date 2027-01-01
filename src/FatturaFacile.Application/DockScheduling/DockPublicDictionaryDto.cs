// <copyright file="DockPublicDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The texts of a public page.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="Scope">The scope.</param>
/// <param name="Version">The version.</param>
/// <param name="Texts">The texts.</param>
public sealed record DockPublicDictionaryDto(
    string Locale, string Scope, string Version, IReadOnlyDictionary<string, string> Texts);
