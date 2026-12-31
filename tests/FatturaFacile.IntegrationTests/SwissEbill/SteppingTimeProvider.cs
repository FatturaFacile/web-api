// <copyright file="SteppingTimeProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.SwissEbill;

/// <summary>A clock that moves on by the same step every time it is read.</summary>
/// <param name="start">The first moment.</param>
/// <param name="step">The step.</param>
internal sealed class SteppingTimeProvider(DateTimeOffset start, TimeSpan step) : TimeProvider
{
    private DateTimeOffset _next = start;

    public override DateTimeOffset GetUtcNow()
    {
        var now = _next;
        _next += step;
        return now;
    }
}
