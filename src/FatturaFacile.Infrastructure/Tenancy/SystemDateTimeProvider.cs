// <copyright file="SystemDateTimeProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Infrastructure.Tenancy;

/// <summary>
/// <see cref="IDateTimeProvider"/> backed by <see cref="TimeProvider"/>.
/// </summary>
/// <param name="timeProvider">The time provider.</param>
public sealed class SystemDateTimeProvider(TimeProvider timeProvider) : IDateTimeProvider
{
    /// <inheritdoc/>
    public DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;
}
