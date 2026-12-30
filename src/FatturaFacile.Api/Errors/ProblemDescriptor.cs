// <copyright file="ProblemDescriptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Errors;

/// <summary>
/// Transport-neutral description of an error response, rendered as RFC 9457 problem details by
/// <see cref="ProblemResponseWriter"/>.
/// </summary>
/// <param name="Status">The HTTP status code.</param>
/// <param name="Code">The stable, machine-readable error code (also the translation key suffix "problems.{code}").</param>
/// <param name="Message">The English fallback detail used when no translation exists.</param>
public sealed record ProblemDescriptor(int Status, string Code, string Message)
{
    /// <summary>
    /// Gets the translation key of the detail when it is not "problems.{code}".
    /// </summary>
    public string? DetailKey { get; init; }

    /// <summary>
    /// Gets the placeholder values of the localized detail.
    /// </summary>
    public IReadOnlyDictionary<string, object?>? Parameters { get; init; }

    /// <summary>
    /// Gets the field errors of a validation failure (snake_case field names).
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Errors { get; init; }

    /// <summary>
    /// Gets additional members of the problem details (for example the "violations" of an eBill payload).
    /// </summary>
    public IReadOnlyDictionary<string, object?>? Extensions { get; init; }

    /// <summary>
    /// Gets the "Retry-After" value in seconds, when the client should retry later.
    /// </summary>
    public int? RetryAfterSeconds { get; init; }
}
