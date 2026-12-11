// <copyright file="ContractCommentAndRoundCloseHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Comments;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Rounds;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractCommentAndRoundCloseHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly DateTime Now = new(2027, 6, 1, 9, 0, 0, DateTimeKind.Utc);
    private readonly InMemoryRepository<ContractDocumentVersion> _versions = new();
    private readonly InMemoryRepository<ContractComment> _comments = new();
    private readonly InMemoryRepository<ContractNegotiationRound> _rounds = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ContractCommentAndRoundCloseHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
    }

    [Fact]
    public async Task AddComment_StoresAnOpenCommentByTheCurrentUser()
    {
        var version = AddVersion();

        var comment = await new CreateContractCommentCommandHandler(_versions, _comments, _user.Object, _unitOfWork.Object)
            .Handle(new CreateContractCommentCommand(version.Id, "  Please reword  ", 4), CancellationToken.None);

        Assert.Equal((version.Id, (Guid?)User, 4, "Please reword", "open"), (comment.DocumentVersionId, comment.AuthorId, comment.LineNumber, comment.Body, comment.Status));
        _ = Assert.Single(_comments.Added);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddComment_WithoutALine_IsNotAnchored()
    {
        var version = AddVersion();

        var comment = await new CreateContractCommentCommandHandler(_versions, _comments, _user.Object, _unitOfWork.Object)
            .Handle(new CreateContractCommentCommand(version.Id, "General remark", null), CancellationToken.None);

        Assert.Null(comment.LineNumber);
    }

    [Fact]
    public async Task AddComment_ToAnUnknownVersion_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new CreateContractCommentCommandHandler(_versions, _comments, _user.Object, _unitOfWork.Object)
            .Handle(new CreateContractCommentCommand(Guid.NewGuid(), "Text", null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.VersionNotFoundCode, error.Code);
        Assert.Empty(_comments.Added);
    }

    [Fact]
    public void TheCommentValidator_LimitsTheTextAndTheLine()
    {
        var validator = new CreateContractCommentCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new CreateContractCommentCommand(id, "Text", null)).IsValid);
        Assert.True(validator.Validate(new CreateContractCommentCommand(id, new string('t', 5000), 1_000_000)).IsValid);
        Assert.False(validator.Validate(new CreateContractCommentCommand(id, null, null)).IsValid);
        Assert.False(validator.Validate(new CreateContractCommentCommand(id, new string('t', 5001), null)).IsValid);
        Assert.False(validator.Validate(new CreateContractCommentCommand(id, "Text", 0)).IsValid);
        Assert.False(validator.Validate(new CreateContractCommentCommand(id, "Text", 1_000_001)).IsValid);
    }

    [Fact]
    public async Task ListComments_ReturnsTheCommentsOfTheVersionOldestFirst()
    {
        var version = AddVersion();
        var other = AddVersion(2);
        var first = new ContractComment(version.Id, null, 1, "First");
        var second = new ContractComment(version.Id, null, null, "Second");
        _comments.Items.Add(second);
        _comments.Items.Add(first);
        _comments.Items.Add(new ContractComment(other.Id, null, null, "Elsewhere"));

        var comments = await new ListContractCommentsQueryHandler(_versions, _comments).Handle(new ListContractCommentsQuery(version.Id), CancellationToken.None);

        Assert.Equal(2, comments.Count);
        Assert.DoesNotContain(comments, c => string.Equals(c.Body, "Elsewhere", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ListComments_OfAnUnknownVersion_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new ListContractCommentsQueryHandler(_versions, _comments).Handle(new ListContractCommentsQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.VersionNotFoundCode, error.Code);
    }

    [Fact]
    public async Task Close_StampsTheOutcome_AndKeepsTheOpeningSummaryWhenNoneIsSent()
    {
        var round = AddRound("Kick-off");
        var handler = CloseHandler();

        var closed = await handler.Handle(new CloseContractRoundCommand(round.Id, ContractRoundOutcomes.Agreed, null), CancellationToken.None);

        Assert.Equal(("closed", "agreed", "Kick-off", (DateTime?)Now), (closed.Status, closed.Outcome, closed.Summary, closed.ClosedAt));
        Assert.Contains(round, _rounds.Updated);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Close_ReplacesTheSummary_WhenOneIsSent()
    {
        var round = AddRound("Kick-off");

        var closed = await CloseHandler().Handle(new CloseContractRoundCommand(round.Id, ContractRoundOutcomes.Countered, "Counter offer"), CancellationToken.None);

        Assert.Equal(("countered", "Counter offer"), (closed.Outcome, closed.Summary));
    }

    [Fact]
    public async Task Close_RefusesARoundThatIsClosedAlready()
    {
        var round = AddRound(null);
        var handler = CloseHandler();
        _ = await handler.Handle(new CloseContractRoundCommand(round.Id, ContractRoundOutcomes.Rejected, null), CancellationToken.None);

        var again = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new CloseContractRoundCommand(round.Id, ContractRoundOutcomes.Agreed, null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.RoundClosedCode, again.Code);
    }

    [Fact]
    public async Task Close_AnUnknownRound_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CloseHandler().Handle(new CloseContractRoundCommand(Guid.NewGuid(), ContractRoundOutcomes.Agreed, null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.RoundNotFoundCode, error.Code);
    }

    [Fact]
    public void TheCloseValidator_NeedsAKnownOutcome_AndLimitsTheSummary()
    {
        var validator = new CloseContractRoundCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new CloseContractRoundCommand(id, "withdrawn", null)).IsValid);
        Assert.True(validator.Validate(new CloseContractRoundCommand(id, "agreed", new string('s', 2000))).IsValid);
        Assert.False(validator.Validate(new CloseContractRoundCommand(id, null, null)).IsValid);
        Assert.False(validator.Validate(new CloseContractRoundCommand(id, "maybe", null)).IsValid);
        Assert.False(validator.Validate(new CloseContractRoundCommand(id, "agreed", new string('s', 2001))).IsValid);
    }

    private CloseContractRoundCommandHandler CloseHandler() => new(_rounds, _calendar.Object, _unitOfWork.Object);

    private ContractDocumentVersion AddVersion(int number = 1)
    {
        var version = new ContractDocumentVersion(ContractKinds.Supplier, Guid.NewGuid(), number, "Body", ContractDocumentVersion.EditSource, new string('c', 64));
        _versions.Items.Add(version);
        return version;
    }

    private ContractNegotiationRound AddRound(string? summary)
    {
        var round = new ContractNegotiationRound(ContractKinds.Supplier, Guid.NewGuid(), 1, summary, null);
        _rounds.Items.Add(round);
        return round;
    }
}
