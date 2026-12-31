// <copyright file="FixedDateTimeProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.IntegrationTests.Privacy;

/// <summary>A date and time provider that always tells the same moment.</summary>
/// <param name="now">The moment.</param>
internal sealed class FixedDateTimeProvider(DateTime now) : IDateTimeProvider
{
    public DateTime UtcNow => now;
}
