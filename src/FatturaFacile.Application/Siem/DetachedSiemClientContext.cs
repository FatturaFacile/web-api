// <copyright file="DetachedSiemClientContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The client of code that serves no HTTP request (desktop, background work).</summary>
public sealed class DetachedSiemClientContext : ISiemClientContext
{
    /// <inheritdoc/>
    public string? IpAddress => null;

    /// <inheritdoc/>
    public string? UserAgent => null;

    /// <inheritdoc/>
    public string? TraceId => null;

    /// <inheritdoc/>
    public string? Header(string name) => null;
}
