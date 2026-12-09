// <copyright file="RequestMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// HTTP method classification used by the access rules, without depending on ASP.NET Core.
/// </summary>
public static class RequestMethods
{
    private static readonly HashSet<string> SafeMethods =
        [with(StringComparer.OrdinalIgnoreCase), "GET", "HEAD", "OPTIONS", "TRACE"];

    /// <summary>
    /// Determines whether a method is safe (read-only): GET, HEAD, OPTIONS or TRACE.
    /// </summary>
    /// <param name="method">The method.</param>
    /// <returns><see langword="true"/> for a safe method.</returns>
    public static bool IsSafe(string? method) => method is not null && SafeMethods.Contains(method);
}
