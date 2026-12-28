// <copyright file="HttpSiemClientContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Application.Siem;

namespace FatturaFacile.Api.Siem;

/// <summary><see cref="ISiemClientContext"/> of the HTTP request.</summary>
/// <param name="accessor">The context accessor.</param>
public sealed class HttpSiemClientContext(IHttpContextAccessor accessor) : ISiemClientContext
{
    /// <inheritdoc/>
    public string? IpAddress => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    /// <inheritdoc/>
    public string? UserAgent => SiemClient.Truncate(Header("User-Agent"), 512);

    /// <inheritdoc/>
    public string? TraceId => TraceContext.TraceId(Header("traceparent")) ?? Activity.Current?.TraceId.ToHexString();

    /// <inheritdoc/>
    public string? Header(string name)
    {
        var value = accessor.HttpContext?.Request.Headers[name].ToString();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
