// <copyright file="RfqCallContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The caller and the clock of an RFQ operation.
/// </summary>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class RfqCallContext(ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>
    /// Gets the signed-in user, or <see langword="null"/> (an anonymous portal call).
    /// </summary>
    public Guid? UserId => currentUser.UserId;

    /// <summary>
    /// Gets the current instant (UTC).
    /// </summary>
    public DateTime UtcNow => clock.UtcNow;

    /// <summary>
    /// Gets the current day (UTC).
    /// </summary>
    public DateOnly Today => DateOnly.FromDateTime(clock.UtcNow);
}
