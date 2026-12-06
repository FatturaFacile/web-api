// <copyright file="ChallengeState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Challenge;

namespace FatturaFacile.Infrastructure.Iam.Challenge;

/// <summary>
/// A cached challenge with its failed answer counter.
/// </summary>
/// <param name="challenge">The challenge.</param>
internal sealed class ChallengeState(TwoFactorChallenge challenge)
{
    private int _failures;

    /// <summary>
    /// Gets the challenge.
    /// </summary>
    public TwoFactorChallenge Challenge { get; } = challenge;

    /// <summary>
    /// Counts a failed answer.
    /// </summary>
    /// <returns>The number of failed answers so far.</returns>
    public int RecordFailure() => Interlocked.Increment(ref _failures);
}
