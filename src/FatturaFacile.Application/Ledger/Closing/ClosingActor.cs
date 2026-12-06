// <copyright file="ClosingActor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Who closes, reopens or approves the fiscal calendar and when: the signed-in user (Laravel took the user of the request and, when its
/// id was not a UUID, a fresh UUIDv7) and the current instant.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ClosingActor(ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>
    /// Gets the identifier of the user to record.
    /// </summary>
    public Guid Id => currentUser.UserId ?? Guid.CreateVersion7();

    /// <summary>
    /// Gets the current instant (UTC).
    /// </summary>
    public DateTime UtcNow => clock.UtcNow;
}
