// <copyright file="OutboxMessageStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// The delivery state of an outbox message: Pending, then Dispatched, or Failed (waiting for a retry) and finally DeadLetter.
/// </summary>
public enum OutboxMessageStatus
{
    /// <summary>Written and not yet delivered.</summary>
    Pending = 0,

    /// <summary>Delivered to every consumer.</summary>
    Dispatched = 1,

    /// <summary>The last attempt failed; another one is scheduled.</summary>
    Failed = 2,

    /// <summary>The retries are exhausted; only an administrator replay delivers it again.</summary>
    DeadLetter = 3,
}
