// <copyright file="RecordingEffects.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>What the test consumers did.</summary>
public sealed class RecordingEffects
{
    private int _failures;

    public ConcurrentQueue<(string Consumer, Guid EventId)> Applied { get; } = new();

    public void FailNext(int times) => _failures = times;

    public void ThrowIfAsked()
    {
        if (Interlocked.Decrement(ref _failures) >= 0)
        {
            throw new InvalidOperationException("The consumer is unavailable.");
        }
    }
}
