// <copyright file="TranslationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The refusals of the translation editor.</summary>
public static class TranslationErrors
{
    /// <summary>A statutory text cannot be changed.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException Locked(string key) =>
        new("translation_locked", $"The text [{key}] is statutory and cannot be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["key"] = key });
}
