// <copyright file="EmailAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.ValueObjects;

/// <summary>
/// A syntactically valid e-mail address, normalized to lower case without surrounding white space.
/// </summary>
public sealed record EmailAddress
{
    /// <summary>
    /// The maximum length of an address (RFC 5321).
    /// </summary>
    public const int MaxLength = 254;

    private EmailAddress(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Gets the normalized address.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Tries to create an address.
    /// </summary>
    /// <param name="value">The raw address.</param>
    /// <param name="email">The normalized address, when valid.</param>
    /// <returns><see langword="true"/> when the address is valid.</returns>
    public static bool TryCreate(string? value, out EmailAddress? email)
    {
        email = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();
        var valid = normalized.Length <= MaxLength && HasValidShape(normalized);

        if (valid)
        {
            email = new EmailAddress(normalized);
        }

        return valid;
    }

    /// <summary>
    /// Creates an address.
    /// </summary>
    /// <param name="value">The raw address.</param>
    /// <returns>The normalized address.</returns>
    /// <exception cref="BusinessRuleViolationException">The address is not valid.</exception>
    public static EmailAddress Create(string? value) =>
        TryCreate(value, out var email) && email is not null
            ? email
            : throw new BusinessRuleViolationException("invalid_email", "The e-mail address is not valid.");

    /// <inheritdoc/>
    public override string ToString() => Value;

    private static bool HasValidShape(string address)
    {
        var at = address.IndexOf('@', StringComparison.Ordinal);
        if (at <= 0 || at != address.AsSpan().LastIndexOf('@') || address.Any(char.IsWhiteSpace))
        {
            return false;
        }

        var dot = address.AsSpan(at + 1).IndexOf('.') + at + 1;
        return dot > at + 1 && address[^1] != '.';
    }
}
