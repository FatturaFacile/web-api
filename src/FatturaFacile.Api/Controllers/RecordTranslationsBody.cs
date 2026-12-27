// <copyright file="RecordTranslationsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The body of the record translations.</summary>
/// <param name="Translations">The texts by locale and field.</param>
public sealed record RecordTranslationsBody(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?>>? Translations);
