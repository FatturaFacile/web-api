// <copyright file="ContractAuthoringEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.UnitTests.Domain.ContractAuthoring;

public sealed class ContractAuthoringEntitiesTests
{
    [Fact]
    public void ANewClause_IsADraftWithoutVersions()
    {
        var clause = new ContractClause("  LIAB-1 ", " Liability ", " Risk ");

        Assert.Equal(("LIAB-1", "Liability", "Risk", ContractClauseStatuses.Draft, 0), (clause.Code, clause.Title, clause.Category, clause.Status, clause.CurrentVersionNo));
    }

    [Fact]
    public void ANewClause_WithABlankCategory_HasNone()
    {
        Assert.Null(new ContractClause("A", "B", "  ").Category);
        _ = Assert.Throws<ArgumentException>(() => new ContractClause(" ", "B", null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractClause(new string('x', ContractClause.CodeMaxLength + 1), "B", null));
    }

    [Fact]
    public void Describe_ChangesTheGivenFields_AndClearsTheCategoryOnRequest()
    {
        var clause = new ContractClause("A", "Title", "Cat");

        clause.Describe(null, "New title", changeCategory: false, newCategory: null);
        Assert.Equal(("A", "New title", "Cat"), (clause.Code, clause.Title, clause.Category));

        clause.Describe("B", null, changeCategory: true, newCategory: null);
        Assert.Equal(("B", "New title", null), (clause.Code, clause.Title, clause.Category));

        clause.Describe(null, null, changeCategory: true, newCategory: "Other");
        Assert.Equal("Other", clause.Category);
    }

    [Fact]
    public void AdvanceTo_OnlyMovesForward()
    {
        var clause = new ContractClause("A", "Title", null);

        clause.AdvanceTo(1);
        clause.AdvanceTo(3);

        Assert.Equal(3, clause.CurrentVersionNo);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => clause.AdvanceTo(3));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => clause.AdvanceTo(2));
    }

    [Fact]
    public void MoveTo_AcceptsOnlyKnownStates()
    {
        var clause = new ContractClause("A", "Title", null);

        clause.MoveTo(ContractClauseStatuses.Approved);

        Assert.Equal(ContractClauseStatuses.Approved, clause.Status);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => clause.MoveTo("published"));
    }

    [Fact]
    public void AVersion_KeepsItsWording()
    {
        var clauseId = Guid.NewGuid();

        var version = new ContractClauseVersion(clauseId, 2, "Text", " note ");

        Assert.Equal((clauseId, 2, "Text", "note"), (version.ClauseId, version.VersionNo, version.Body, version.ChangeNote));
        _ = Assert.Throws<ArgumentException>(() => new ContractClauseVersion(clauseId, 1, " ", null));
        Assert.Null(new ContractClauseVersion(clauseId, 1, "Text", " ").ChangeNote);
    }

    [Fact]
    public void AFallback_NeedsARankFromOne()
    {
        var clauseId = Guid.NewGuid();

        var fallback = new ContractClauseFallback(clauseId, 1, "Softer", "Body", requiresApproval: true);

        Assert.Equal((clauseId, 1, "Softer", "Body", true), (fallback.ClauseId, fallback.Rank, fallback.Title, fallback.Body, fallback.RequiresApproval));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractClauseFallback(clauseId, 0, "Softer", "Body", requiresApproval: false));
        _ = Assert.Throws<ArgumentException>(() => new ContractClauseFallback(clauseId, 1, " ", "Body", requiresApproval: false));
    }

    [Fact]
    public void ADocumentVersion_RecordsItsOrigin()
    {
        var contractId = Guid.NewGuid();
        var version = new ContractDocumentVersion(ContractKinds.Supplier, contractId, 1, "Body", ContractDocumentVersion.EditSource, new string('a', 64));
        var round = Guid.NewGuid();
        var author = Guid.NewGuid();
        var template = Guid.NewGuid();

        version.RecordOrigin(round, author, "notes", template, /*lang=json,strict*/ "{\"a\":1}");

        Assert.Equal((round, author, "notes", template, /*lang=json,strict*/ "{\"a\":1}"), (version.RoundId, version.AuthorId, version.Notes, version.TemplateId, version.Variables));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractDocumentVersion("other", contractId, 1, "Body", "edit", "hash"));
        _ = Assert.Throws<ArgumentNullException>(() => new ContractDocumentVersion(ContractKinds.Customer, contractId, 1, null!, "edit", "hash"));
    }

    [Fact]
    public void AComment_StartsOpen_AndResolvesOnce()
    {
        var comment = new ContractComment(Guid.NewGuid(), Guid.NewGuid(), 4, "Please reword");
        var by = Guid.NewGuid();
        var at = new DateTime(2027, 1, 1, 8, 0, 0, DateTimeKind.Utc);

        Assert.False(comment.IsResolved);
        comment.Resolve(by, at);

        Assert.True(comment.IsResolved);
        Assert.Equal((ContractComment.ResolvedStatus, by, (DateTime?)at), (comment.Status, comment.ResolvedBy, comment.ResolvedAt));
        _ = Assert.Throws<ArgumentException>(() => new ContractComment(Guid.NewGuid(), null, null, " "));
    }

    [Fact]
    public void ARound_OpensThenClosesWithAnOutcome()
    {
        var round = new ContractNegotiationRound(ContractKinds.Supplier, Guid.NewGuid(), 1, "  Kick-off  ", Guid.NewGuid());
        var at = new DateTime(2027, 1, 2, 8, 0, 0, DateTimeKind.Utc);

        Assert.True(round.IsOpen);
        Assert.Equal("Kick-off", round.Summary);

        round.Close(ContractRoundOutcomes.Agreed, null, at);
        Assert.False(round.IsOpen);
        Assert.Equal((ContractNegotiationRound.ClosedStatus, ContractRoundOutcomes.Agreed, "Kick-off", (DateTime?)at), (round.Status, round.Outcome, round.Summary, round.ClosedAt));

        round.Close(ContractRoundOutcomes.Countered, "Final words", at);
        Assert.Equal("Final words", round.Summary);
    }

    [Fact]
    public void ARound_RejectsUnknownKindsAndOutcomes()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractNegotiationRound("other", Guid.NewGuid(), 1, null, null));
        var round = new ContractNegotiationRound(ContractKinds.Customer, Guid.NewGuid(), 1, null, null);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => round.Close("won", null, DateTime.UtcNow));
    }

    [Fact]
    public void TheKindsAndOutcomes_AreTheLegacyOnes()
    {
        Assert.Equal(new[] { "customer", "supplier" }, ContractKinds.All);
        Assert.Equal(new[] { "agreed", "countered", "rejected", "withdrawn" }, ContractRoundOutcomes.All);
        Assert.Equal(new[] { "draft", "approved", "retired" }, ContractClauseStatuses.All);
    }
}
