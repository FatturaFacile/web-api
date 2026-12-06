// <copyright file="UserSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// An authenticated session of the signed-in user.
/// </summary>
public sealed record UserSessionDto
{
    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the kind: "session" for a cookie, "token" for a bearer token.
    /// </summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>
    /// Gets the authentication method.
    /// </summary>
    public string AuthMethod { get; init; } = string.Empty;

    /// <summary>
    /// Gets the client address.
    /// </summary>
    public string? IpAddress { get; init; }

    /// <summary>
    /// Gets the user agent.
    /// </summary>
    public string? UserAgent { get; init; }

    /// <summary>
    /// Gets the instant the session started.
    /// </summary>
    public DateTime StartedAt { get; init; }

    /// <summary>
    /// Gets the instant of the last request.
    /// </summary>
    public DateTime LastActivityAt { get; init; }

    /// <summary>
    /// Gets a value indicating whether this is the session that made the request.
    /// </summary>
    public bool Current { get; init; }
}
