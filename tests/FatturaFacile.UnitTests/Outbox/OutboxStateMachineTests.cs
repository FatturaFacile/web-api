// <copyright file="OutboxStateMachineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class OutboxStateMachineTests
{
    private static readonly OutboxRetryPolicy Policy = new(2, TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1));

    private static readonly DateTime Now = ManualTimeProvider.Start.UtcDateTime;

    [Theory]
    [InlineData(OutboxMessageStatus.Pending, OutboxMessageStatus.Dispatched, true)]
    [InlineData(OutboxMessageStatus.Pending, OutboxMessageStatus.Failed, true)]
    [InlineData(OutboxMessageStatus.Pending, OutboxMessageStatus.DeadLetter, true)]
    [InlineData(OutboxMessageStatus.Failed, OutboxMessageStatus.Dispatched, true)]
    [InlineData(OutboxMessageStatus.Failed, OutboxMessageStatus.Failed, true)]
    [InlineData(OutboxMessageStatus.Failed, OutboxMessageStatus.DeadLetter, true)]
    [InlineData(OutboxMessageStatus.DeadLetter, OutboxMessageStatus.Pending, true)]
    [InlineData(OutboxMessageStatus.Pending, OutboxMessageStatus.Pending, false)]
    [InlineData(OutboxMessageStatus.DeadLetter, OutboxMessageStatus.Dispatched, false)]
    [InlineData(OutboxMessageStatus.Dispatched, OutboxMessageStatus.Pending, false)]
    [InlineData(OutboxMessageStatus.Dispatched, OutboxMessageStatus.Failed, false)]
    public void CanTransition_AllowsOnlyTheDocumentedMoves(OutboxMessageStatus from, OutboxMessageStatus to, bool allowed) =>
        Assert.Equal(allowed, OutboxStateMachine.CanTransition(from, to));

    [Fact]
    public void Failures_BackOffAndThenDeadLetter()
    {
        var message = OutboxSamples.Message();

        OutboxStateMachine.MarkFailed(message, "first", Now, Policy);
        Assert.Equal((OutboxMessageStatus.Failed, 1, Now.AddSeconds(10)), (message.Status, message.Attempts, message.NextAttemptAt));

        OutboxStateMachine.MarkFailed(message, "second", Now, Policy);
        Assert.Equal((OutboxMessageStatus.Failed, 2, Now.AddSeconds(20)), (message.Status, message.Attempts, message.NextAttemptAt));

        OutboxStateMachine.MarkFailed(message, "third", Now, Policy);
        Assert.Equal((OutboxMessageStatus.DeadLetter, 3, "third"), (message.Status, message.Attempts, message.LastError));
        Assert.Equal(Now, message.DeadLetteredAt);
    }

    [Fact]
    public void MarkFailed_TruncatesALongError()
    {
        var message = OutboxSamples.Message();

        OutboxStateMachine.MarkFailed(message, new string('x', OutboxStateMachine.MaxErrorLength + 10), Now, Policy);

        Assert.Equal(OutboxStateMachine.MaxErrorLength, message.LastError!.Length);
    }

    [Fact]
    public void MarkDispatched_IsFinalAndClearsTheError()
    {
        var message = OutboxSamples.Message();
        OutboxStateMachine.MarkFailed(message, "boom", Now, Policy);

        OutboxStateMachine.MarkDispatched(message, Now);

        Assert.Equal((OutboxMessageStatus.Dispatched, Now, null), (message.Status, message.DispatchedAt, message.LastError));
        Assert.Throws<InvalidOperationException>(() => OutboxStateMachine.MarkFailed(message, "late", Now, Policy));
        Assert.Throws<InvalidOperationException>(() => OutboxStateMachine.ResetForReplay(message, Now));
    }

    [Fact]
    public void ResetForReplay_GivesAFreshRetryBudget()
    {
        var message = OutboxSamples.Message(sequence: 42);
        OutboxStateMachine.MarkFailed(message, "boom", Now, new OutboxRetryPolicy(0, TimeSpan.Zero, TimeSpan.Zero));
        message.ClaimToken = Guid.CreateVersion7();
        message.LeaseUntil = Now;

        OutboxStateMachine.ResetForReplay(message, Now.AddHours(1));

        Assert.Equal((OutboxMessageStatus.Pending, 0, 1, 42L), (message.Status, message.Attempts, message.ReplayCount, message.Sequence));
        Assert.Equal(Now.AddHours(1), message.NextAttemptAt);
        Assert.Null(message.DeadLetteredAt);
        Assert.Null(message.ClaimToken);
        Assert.Null(message.LeaseUntil);
        Assert.Null(message.LastError);
    }

    [Theory]
    [InlineData(1, 5)]
    [InlineData(2, 10)]
    [InlineData(3, 20)]
    [InlineData(5, 60)]
    [InlineData(500, 60)]
    public void DelayFor_DoublesUpToTheCeiling(int failures, int seconds)
    {
        var policy = new OutboxRetryPolicy(10, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(60));

        Assert.Equal(TimeSpan.FromSeconds(seconds), policy.DelayFor(failures));
    }

    [Fact]
    public void RetryPolicy_RejectsImpossibleValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OutboxRetryPolicy(-1, TimeSpan.Zero, TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OutboxRetryPolicy(1, TimeSpan.FromSeconds(-1), TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OutboxRetryPolicy(1, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OutboxRetryPolicy(1, TimeSpan.Zero, TimeSpan.Zero).DelayFor(0));
    }

    [Fact]
    public void Entities_AssignTheirIdentityAndTenant()
    {
        var tenant = Guid.CreateVersion7();
        var message = new OutboxMessage();
        var inbox = new InboxMessage();
        var schema = new EventSchema();

        message.EnsureIdentity();
        inbox.EnsureIdentity();
        schema.EnsureIdentity();
        message.AssignTenant(tenant);
        inbox.AssignTenant(tenant);
        var assigned = message.Id;
        message.EnsureIdentity();

        Assert.Equal(assigned, message.Id);
        Assert.All(new[] { message.Id, inbox.Id, schema.Id }, id => Assert.Equal(7, id.Version));
        Assert.Equal((tenant, tenant), (message.TenantId, inbox.TenantId));
    }
}
