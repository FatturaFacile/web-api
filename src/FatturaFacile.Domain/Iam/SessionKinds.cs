// <copyright file="SessionKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// The kinds of authenticated session of an account (the "{kind}" segment of the sessions API).
/// </summary>
public static class SessionKinds
{
    /// <summary>
    /// A cookie session of the SPA.
    /// </summary>
    public const string Session = "session";

    /// <summary>
    /// A bearer token of an API or desktop client.
    /// </summary>
    public const string Token = "token";

    /// <summary>
    /// Determines whether a value is a known session kind.
    /// </summary>
    /// <param name="kind">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? kind) =>
        string.Equals(kind, Session, StringComparison.Ordinal) || string.Equals(kind, Token, StringComparison.Ordinal);
}
