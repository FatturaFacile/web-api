// <copyright file="IClientInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// The network identity of the current request, used by the audit trail and the session list.
/// </summary>
public interface IClientInfo
{
    /// <summary>
    /// Gets the client address.
    /// </summary>
    public string? IpAddress { get; }

    /// <summary>
    /// Gets the user agent.
    /// </summary>
    public string? UserAgent { get; }

    /// <summary>
    /// Gets a value indicating whether the request signs in with the session cookie (otherwise with bearer tokens).
    /// </summary>
    public bool UsesCookies { get; }

    /// <summary>
    /// Gets the identifier of the session that authenticated the request, when the request carries one.
    /// </summary>
    public Guid? CurrentSessionId { get; }
}
