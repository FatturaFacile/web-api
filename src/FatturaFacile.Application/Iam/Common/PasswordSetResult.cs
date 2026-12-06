// <copyright file="PasswordSetResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// The outcome of setting a password.
/// </summary>
/// <param name="Succeeded">Whether the password was stored.</param>
/// <param name="Errors">The reasons of a refusal.</param>
public sealed record PasswordSetResult(bool Succeeded, IReadOnlyList<string> Errors)
{
    /// <summary>
    /// Gets the successful outcome.
    /// </summary>
    public static PasswordSetResult Success { get; } = new(Succeeded: true, Errors: []);

    /// <summary>
    /// Creates a refusal.
    /// </summary>
    /// <param name="errors">The reasons.</param>
    /// <returns>The outcome.</returns>
    public static PasswordSetResult Failure(IEnumerable<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return new PasswordSetResult(Succeeded: false, Errors: [.. errors]);
    }
}
