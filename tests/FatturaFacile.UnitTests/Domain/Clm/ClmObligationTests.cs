// <copyright file="ClmObligationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;

namespace FatturaFacile.UnitTests.Domain.Clm;

public sealed class ClmObligationTests
{
    private static readonly Guid Contract = Guid.NewGuid();
    private static readonly DateOnly Due = new(2027, 1, 31);

    [Fact]
    public void ANewObligation_IsPending_AndOpen()
    {
        var obligation = Obligation();

        Assert.Equal(ClmObligationStatuses.Pending, obligation.Status);
        Assert.False(obligation.IsClosed);
    }

    [Fact]
    public void Revise_ChangesOnlyTheFieldsThatAreGiven()
    {
        var obligation = Obligation();
        obligation.Describe("First text", "FREQ=MONTHLY");

        obligation.Revise("New title", null, ClmObligationTypes.PriceReview, new DateOnly(2027, 3, 1), null, ClmObligationStatuses.InProgress);

        Assert.Equal("New title", obligation.Title);
        Assert.Equal("First text", obligation.Description);
        Assert.Equal(ClmObligationTypes.PriceReview, obligation.ObligationType);
        Assert.Equal(new DateOnly(2027, 3, 1), obligation.DueDate);
        Assert.Equal("FREQ=MONTHLY", obligation.RecurrenceRule);
        Assert.Equal(ClmObligationStatuses.InProgress, obligation.Status);
    }

    [Fact]
    public void Revise_WithNothing_KeepsEverything()
    {
        var obligation = Obligation();

        obligation.Revise(null, null, null, null, null, null);

        Assert.Equal("Deliver the report", obligation.Title);
        Assert.Equal(Due, obligation.DueDate);
        Assert.Equal(ClmObligationStatuses.Pending, obligation.Status);
    }

    [Fact]
    public void Revise_RejectsUnknownKindsAndStates()
    {
        var obligation = Obligation();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => obligation.Revise(null, null, "Nope", null, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => obligation.Revise(null, null, null, null, null, "Nope"));
        _ = Assert.Throws<ArgumentException>(() => obligation.Revise(" ", null, null, null, null, null));
    }

    [Theory]
    [InlineData(ClmObligationStatuses.Completed)]
    [InlineData(ClmObligationStatuses.Waived)]
    public void Close_StampsTheClosing_AndClosesTheObligation(string status)
    {
        var obligation = Obligation();
        var by = Guid.NewGuid();
        var evidence = Guid.NewGuid();
        var at = new DateTime(2027, 2, 1, 10, 0, 0, DateTimeKind.Utc);

        obligation.Close(status, at, by, evidence, "Done");

        Assert.True(obligation.IsClosed);
        Assert.Equal(status, obligation.Status);
        Assert.Equal((at, by, evidence, "Done"), (obligation.CompletedAt, obligation.CompletedByUserId, obligation.EvidenceDocumentId, obligation.CompletionNotes));
    }

    [Fact]
    public void Close_RefusesAStateThatDoesNotClose()
    {
        var obligation = Obligation();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => obligation.Close(ClmObligationStatuses.Pending, DateTime.UtcNow, null, null, null));
    }

    [Fact]
    public void SpawnNext_CopiesTheObligation_AndPointsBack()
    {
        var obligation = Obligation();
        var tenant = Guid.NewGuid();
        var owner = Guid.NewGuid();
        obligation.AssignTenant(tenant);
        obligation.AssignOwner(owner);
        obligation.Describe("Text", "FREQ=YEARLY");

        var next = obligation.SpawnNext(new DateOnly(2028, 1, 31));

        Assert.NotEqual(obligation.Id, next.Id);
        Assert.Equal(obligation.Id, next.ParentObligationId);
        Assert.Equal((Contract, "Deliver the report", "Text", "FREQ=YEARLY", owner, tenant), (next.ContractId, next.Title, next.Description, next.RecurrenceRule, next.OwnerUserId, next.TenantId));
        Assert.Equal(new DateOnly(2028, 1, 31), next.DueDate);
        Assert.Equal(ClmObligationStatuses.Pending, next.Status);
    }

    private static ClmContractObligation Obligation() => new(Contract, "Deliver the report", ClmObligationTypes.Deliverable, Due);
}
