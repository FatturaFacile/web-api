// <copyright file="ISiemClientContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The client behind the current request.</summary>
public interface ISiemClientContext
{
    /// <summary>Gets the client address.</summary>
    public string? IpAddress { get; }

    /// <summary>Gets the user agent.</summary>
    public string? UserAgent { get; }

    /// <summary>Gets the W3C trace identifier of the request.</summary>
    public string? TraceId { get; }

    /// <summary>Reads a request header.</summary>
    /// <param name="name">The header.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public string? Header(string name);
}
