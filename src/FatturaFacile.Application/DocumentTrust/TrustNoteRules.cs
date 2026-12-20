// <copyright file="TrustNoteRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The check the disposal commands share for their note.</summary>
public static class TrustNoteRules
{
    /// <summary>The longest note, in characters.</summary>
    public const int MaxLength = 500;

    /// <summary>Checks the note.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="note">The note.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(string? note, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (note is { Length: > MaxLength })
        {
            context.AddFailure("note", $"The note field must not be greater than {MaxLength} characters.");
        }
    }

    /// <summary>Cleans a note.</summary>
    /// <param name="note">The note.</param>
    /// <returns>The trimmed note, or <see langword="null"/> when it is blank.</returns>
    public static string? Clean(string? note) => string.IsNullOrWhiteSpace(note) ? null : note.Trim();
}
