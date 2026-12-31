// <copyright file="OutboxRetryPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// Exponential backoff of the failed deliveries: the delay doubles with every failure, up to a ceiling.
/// </summary>
public sealed record OutboxRetryPolicy
{
    /// <summary>Above this exponent the doubled delay can no longer be represented.</summary>
    private const int MaxExponent = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="OutboxRetryPolicy"/> class.
    /// </summary>
    /// <param name="maxRetries">The retries after the first attempt; zero dead-letters on the first failure.</param>
    /// <param name="baseDelay">The delay after the first failure.</param>
    /// <param name="maxDelay">The longest delay.</param>
    /// <exception cref="ArgumentOutOfRangeException">A value is negative, or the ceiling is below the base delay.</exception>
    public OutboxRetryPolicy(int maxRetries, TimeSpan baseDelay, TimeSpan maxDelay)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxRetries);
        ArgumentOutOfRangeException.ThrowIfLessThan(baseDelay, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxDelay, baseDelay);
        MaxRetries = maxRetries;
        BaseDelay = baseDelay;
        MaxDelay = maxDelay;
    }

    /// <summary>Gets the retries after the first attempt.</summary>
    public int MaxRetries { get; }

    /// <summary>Gets the delay after the first failure.</summary>
    public TimeSpan BaseDelay { get; }

    /// <summary>Gets the longest delay.</summary>
    public TimeSpan MaxDelay { get; }

    /// <summary>
    /// Gets the delay before the attempt that follows a number of failures.
    /// </summary>
    /// <param name="failedAttempts">The failures so far, at least one.</param>
    /// <returns>The base delay times two to the power of the previous failures, at most <see cref="MaxDelay"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">There is no failure yet.</exception>
    public TimeSpan DelayFor(int failedAttempts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(failedAttempts, 1);
        var exponent = Math.Min(failedAttempts - 1, MaxExponent);
        var ticks = BaseDelay.Ticks * Math.Pow(2, exponent);
        return ticks >= MaxDelay.Ticks ? MaxDelay : TimeSpan.FromTicks((long)ticks);
    }
}
