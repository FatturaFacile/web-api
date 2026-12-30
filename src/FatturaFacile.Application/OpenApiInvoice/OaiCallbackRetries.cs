// <copyright file="OaiCallbackRetries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>When a callback that could not be applied is tried again.</summary>
public static class OaiCallbackRetries
{
    private static readonly int[] BackoffSeconds = [30, 120, 600, 1800];

    /// <summary>Gets a value indicating whether the worker tries a failed callback again now.</summary>
    /// <param name="attempts">The attempts made.</param>
    /// <param name="lastAttempt">When the last one ended.</param>
    /// <param name="now">The instant.</param>
    /// <returns>Whether it is due.</returns>
    public static bool IsDue(int attempts, DateTime? lastAttempt, DateTime now) =>
        attempts <= BackoffSeconds.Length
        && (lastAttempt ?? DateTime.MinValue) <= now.AddSeconds(-BackoffSeconds[Math.Max(0, attempts - 1)]);
}
