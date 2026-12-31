// <copyright file="OutboxStateMachine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// The only place where the delivery state of an <see cref="OutboxMessage"/> changes.
/// </summary>
public static class OutboxStateMachine
{
    /// <summary>The longest stored error text.</summary>
    public const int MaxErrorLength = 2000;

    /// <summary>
    /// Tells whether a message may move from one state to another. Dispatched is final; a dead letter can only go back to
    /// Pending, through a replay.
    /// </summary>
    /// <param name="from">The current state.</param>
    /// <param name="to">The target state.</param>
    /// <returns><see langword="true"/> for an allowed transition.</returns>
    public static bool CanTransition(OutboxMessageStatus from, OutboxMessageStatus to) => from switch
    {
        OutboxMessageStatus.Pending or OutboxMessageStatus.Failed => to is OutboxMessageStatus.Dispatched or OutboxMessageStatus.Failed or OutboxMessageStatus.DeadLetter,
        OutboxMessageStatus.DeadLetter => to is OutboxMessageStatus.Pending,
        OutboxMessageStatus.Dispatched => false,
        _ => false,
    };

    /// <summary>
    /// Records a successful delivery.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="now">The current moment (UTC).</param>
    /// <exception cref="InvalidOperationException">The transition is not allowed.</exception>
    public static void MarkDispatched(OutboxMessage message, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(message);
        Move(message, OutboxMessageStatus.Dispatched);
        message.DispatchedAt = now;
        message.LastError = null;
    }

    /// <summary>
    /// Records a failed delivery: schedules a retry with backoff, or dead-letters the message when the retries are exhausted.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="error">The failure.</param>
    /// <param name="now">The current moment (UTC).</param>
    /// <param name="policy">The retry policy.</param>
    /// <exception cref="InvalidOperationException">The transition is not allowed.</exception>
    public static void MarkFailed(OutboxMessage message, string error, DateTime now, OutboxRetryPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(error);
        ArgumentNullException.ThrowIfNull(policy);
        var attempts = message.Attempts + 1;
        var exhausted = attempts > policy.MaxRetries;
        Move(message, exhausted ? OutboxMessageStatus.DeadLetter : OutboxMessageStatus.Failed);
        message.Attempts = attempts;
        message.LastError = error.Length > MaxErrorLength ? error[..MaxErrorLength] : error;
        if (exhausted)
        {
            message.DeadLetteredAt = now;
        }
        else
        {
            message.NextAttemptAt = now + policy.DelayFor(attempts);
        }
    }

    /// <summary>
    /// Makes a dead letter due again with a fresh retry budget. The identifier and the sequence are kept, so consumers
    /// that already processed it ignore it and the order of the aggregate is preserved.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="now">The current moment (UTC).</param>
    /// <exception cref="InvalidOperationException">The message is not a dead letter.</exception>
    public static void ResetForReplay(OutboxMessage message, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(message);
        Move(message, OutboxMessageStatus.Pending);
        message.Attempts = 0;
        message.NextAttemptAt = now;
        message.LastError = null;
        message.DeadLetteredAt = null;
        message.ClaimToken = null;
        message.LeaseUntil = null;
        message.ReplayCount++;
    }

    private static void Move(OutboxMessage message, OutboxMessageStatus target)
    {
        if (!CanTransition(message.Status, target))
        {
            throw new InvalidOperationException($"An outbox entry cannot move from {message.Status} to {target}.");
        }

        message.Status = target;
    }
}
