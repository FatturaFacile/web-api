// <copyright file="ContractClauseHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractClauseHandlerTests
{
    private readonly InMemoryRepository<ContractClause> _clauses = new();
    private readonly InMemoryRepository<ContractClauseVersion> _versions = new();
    private readonly InMemoryRepository<ContractClauseFallback> _fallbacks = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Create_StoresTheClauseWithItsFirstVersion()
    {
        var created = await new CreateContractClauseCommandHandler(_clauses, _versions, _unitOfWork.Object)
            .Handle(new CreateContractClauseCommand(" LIAB ", "Liability", "Risk", "Text", "first"), CancellationToken.None);

        var clause = Assert.Single(_clauses.Added);
        var version = Assert.Single(_versions.Added);
        Assert.Equal((ContractClauseStatuses.Draft, 1, clause.Id, 1), (clause.Status, clause.CurrentVersionNo, version.ClauseId, version.VersionNo));
        Assert.Equal(("LIAB", "Text", "first"), (created.Code, created.CurrentBody, Assert.Single(created.Versions!).ChangeNote));
        Assert.Empty(created.Fallbacks!);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Get_ReturnsTheVersionsAndFallbacksInOrder()
    {
        var clause = AddClause();
        AddVersion(clause, 2, "Second");
        AddVersion(clause, 1, "First");
        clause.AdvanceTo(2);
        _ = AddFallback(clause, 2, "Two");
        _ = AddFallback(clause, 1, "One");

        var dto = await new GetContractClauseQueryHandler(Catalogue()).Handle(new GetContractClauseQuery(clause.Id), CancellationToken.None);

        Assert.Equal("Second", dto.CurrentBody);
        Assert.Equal("1,2", string.Join(',', dto.Versions!.Select(v => v.VersionNo)));
        Assert.Equal("1,2", string.Join(',', dto.Fallbacks!.Select(f => f.Rank)));
    }

    [Fact]
    public async Task Get_OfAnUnknownClause_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetContractClauseQueryHandler(Catalogue()).Handle(new GetContractClauseQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.ClauseNotFoundCode, error.Code);
    }

    [Fact]
    public async Task Update_ChangesTheSentFields_AndClearsTheCategoryWhenSentNull()
    {
        var clause = AddClause();
        var handler = new UpdateContractClauseCommandHandler(Catalogue(), _clauses, _unitOfWork.Object);

        var renamed = await handler.Handle(new UpdateContractClauseCommand(clause.Id) { Title = new Optional<string?>("Renamed") }, CancellationToken.None);
        var cleared = await handler.Handle(new UpdateContractClauseCommand(clause.Id) { Category = new Optional<string?>(value: null) }, CancellationToken.None);

        Assert.Equal(("Renamed", "Cat"), (renamed.Title, renamed.Category));
        Assert.Null(cleared.Category);
        Assert.Equal("Renamed", cleared.Title);
    }

    [Fact]
    public async Task AddVersion_FollowsTheHighestNumber_AndMovesTheClause()
    {
        var clause = AddClause();
        AddVersion(clause, 1, "First");
        AddVersion(clause, 3, "Third");

        var dto = await AddVersionHandler().Handle(new AddContractClauseVersionCommand(clause.Id, "Fourth", "note"), CancellationToken.None);

        Assert.Equal(4, clause.CurrentVersionNo);
        Assert.Equal("Fourth", dto.CurrentBody);
        Assert.Equal(3, dto.Versions!.Count);
        Assert.Contains(clause, _clauses.Updated);
    }

    [Fact]
    public async Task AddVersion_ToARetiredClause_IsRefused()
    {
        var clause = AddClause();
        clause.MoveTo(ContractClauseStatuses.Retired);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => AddVersionHandler().Handle(new AddContractClauseVersionCommand(clause.Id, "Text", null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.RetiredNoVersionsCode, error.Code);
        Assert.Empty(_versions.Added);
    }

    [Fact]
    public async Task Transition_ApprovesAClauseWithAVersion_AndRetiresIt()
    {
        var clause = AddClause();
        AddVersion(clause, 1, "First");
        clause.AdvanceTo(1);
        var handler = TransitionHandler();

        var approved = await handler.Handle(new TransitionContractClauseCommand(clause.Id, ContractClauseStatuses.Approved), CancellationToken.None);
        var retired = await handler.Handle(new TransitionContractClauseCommand(clause.Id, ContractClauseStatuses.Retired), CancellationToken.None);
        var stillRetired = await handler.Handle(new TransitionContractClauseCommand(clause.Id, ContractClauseStatuses.Retired), CancellationToken.None);

        Assert.Equal(ContractClauseStatuses.Approved, approved.Status);
        Assert.Equal(ContractClauseStatuses.Retired, retired.Status);
        Assert.Equal(ContractClauseStatuses.Retired, stillRetired.Status);
    }

    [Fact]
    public async Task Transition_RefusesToApproveWithoutAVersion_AndToReuseARetiredClause()
    {
        var empty = AddClause();
        var retired = AddClause("OLD");
        retired.MoveTo(ContractClauseStatuses.Retired);

        var noVersion = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => TransitionHandler().Handle(new TransitionContractClauseCommand(empty.Id, ContractClauseStatuses.Approved), CancellationToken.None));
        var reused = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => TransitionHandler().Handle(new TransitionContractClauseCommand(retired.Id, ContractClauseStatuses.Draft), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.NoVersionToApproveCode, noVersion.Code);
        Assert.Equal(ContractAuthoringErrors.RetiredNoReuseCode, reused.Code);
    }

    [Fact]
    public async Task AddFallback_TakesTheNextFreeRank_OrTheGivenOne()
    {
        var clause = AddClause();
        var handler = FallbackHandler();

        var first = await handler.Handle(new AddContractClauseFallbackCommand(clause.Id, "Soft", "Body", null, null), CancellationToken.None);
        var second = await handler.Handle(new AddContractClauseFallbackCommand(clause.Id, "Softer", "Body", null, true), CancellationToken.None);
        var tenth = await handler.Handle(new AddContractClauseFallbackCommand(clause.Id, "Tenth", "Body", 10, false), CancellationToken.None);

        Assert.Equal(1, Assert.Single(first.Fallbacks!).Rank);
        Assert.Equal("1,2", string.Join(',', second.Fallbacks!.Select(f => f.Rank)));
        Assert.Equal("1,2,10", string.Join(',', tenth.Fallbacks!.Select(f => f.Rank)));
        Assert.Equal("False,True,False", string.Join(',', tenth.Fallbacks!.Select(f => f.RequiresApproval)));
    }

    [Fact]
    public async Task AddFallback_WithATakenRank_IsRefused()
    {
        var clause = AddClause();
        _ = AddFallback(clause, 3, "Three");

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FallbackHandler().Handle(new AddContractClauseFallbackCommand(clause.Id, "Again", "Body", 3, null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.RankUsedCode, error.Code);
    }

    [Fact]
    public async Task DeleteFallback_RemovesItOnlyFromItsClause()
    {
        var clause = AddClause();
        var other = AddClause("OTHER");
        var fallback = AddFallback(clause, 1, "One");
        var handler = new DeleteContractClauseFallbackCommandHandler(Catalogue(), _fallbacks, _unitOfWork.Object);

        var foreign = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContractClauseFallbackCommand(other.Id, fallback.Id), CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContractClauseFallbackCommand(clause.Id, Guid.NewGuid()), CancellationToken.None));
        _ = await handler.Handle(new DeleteContractClauseFallbackCommand(clause.Id, fallback.Id), CancellationToken.None);

        Assert.Equal(ContractAuthoringErrors.FallbackNotFoundCode, foreign.Code);
        Assert.Equal(ContractAuthoringErrors.FallbackNotFoundCode, unknown.Code);
        Assert.Empty(_fallbacks.Items);
    }

    [Fact]
    public async Task List_ThroughTheGrid_PresentsClausesWithoutVersions()
    {
        var clause = AddClause();
        var grid = new Mock<FatturaFacile.Application.Grid.IGridQuery>();
        _ = grid.Setup(g => g.ExecuteAsync(
                It.IsAny<IQueryable<ContractClause>>(),
                ContractClauseGridColumns.Map,
                It.IsAny<FatturaFacile.Application.Grid.GridRequest>(),
                It.IsAny<Func<IQueryable<ContractClause>, IQueryable<ContractClause>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(FatturaFacile.Application.Grid.GridResult.FromPage(new FatturaFacile.Application.Grid.GridPagedResult<ContractClause>([clause], 1, 1, 25)));

        var result = await new ListContractClausesQueryHandler(_clauses, grid.Object).Handle(
            new ListContractClausesQuery(FatturaFacile.Application.Grid.GridRequest.Default, new ContractClauseFilter("draft", "Cat", "LI")),
            CancellationToken.None);

        var row = Assert.Single(result.Page!.Items);
        Assert.Equal(clause.Id, row.Id);
        Assert.Null(row.Versions);
        Assert.Null(row.Fallbacks);
    }

    [Fact]
    public async Task Create_Validator_RejectsATakenCode_AndMissingFields()
    {
        _ = AddClause("TAKEN");
        var validator = new CreateContractClauseCommandValidator(_clauses);

        var taken = await validator.ValidateAsync(new CreateContractClauseCommand(" TAKEN ", "Title", null, "Body", null));
        var empty = await validator.ValidateAsync(new CreateContractClauseCommand(null, null, null, null, null));
        var valid = await validator.ValidateAsync(new CreateContractClauseCommand("NEW", "Title", "Cat", "Body", "note"));

        Assert.Equal(new[] { "Code" }, taken.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).ToArray());
        Assert.Equal(new[] { "Body", "Code", "Title" }, empty.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray());
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task Update_Validator_RequiresTheFieldsThatAreSent()
    {
        var validator = new UpdateContractClauseCommandValidator();

        var nothing = await validator.ValidateAsync(new UpdateContractClauseCommand(Guid.NewGuid()));
        var empty = await validator.ValidateAsync(new UpdateContractClauseCommand(Guid.NewGuid())
        {
            Code = new Optional<string?>(value: null),
            Title = new Optional<string?>(new string('t', ContractClause.TitleMaxLength + 1)),
            Category = new Optional<string?>(value: null),
        });

        Assert.True(nothing.IsValid);
        Assert.Equal(new[] { "code", "title" }, empty.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void TheOtherValidators_FollowTheLegacyRules()
    {
        var version = new AddContractClauseVersionCommandValidator();
        var status = new TransitionContractClauseCommandValidator();
        var fallback = new AddContractClauseFallbackCommandValidator();

        Assert.False(version.Validate(new AddContractClauseVersionCommand(Guid.NewGuid(), null, null)).IsValid);
        Assert.False(version.Validate(new AddContractClauseVersionCommand(Guid.NewGuid(), "x", new string('n', 501))).IsValid);
        Assert.True(version.Validate(new AddContractClauseVersionCommand(Guid.NewGuid(), "x", null)).IsValid);
        Assert.False(status.Validate(new TransitionContractClauseCommand(Guid.NewGuid(), null)).IsValid);
        Assert.False(status.Validate(new TransitionContractClauseCommand(Guid.NewGuid(), "published")).IsValid);
        Assert.True(status.Validate(new TransitionContractClauseCommand(Guid.NewGuid(), "approved")).IsValid);
        Assert.False(fallback.Validate(new AddContractClauseFallbackCommand(Guid.NewGuid(), null, null, null, null)).IsValid);
        Assert.False(fallback.Validate(new AddContractClauseFallbackCommand(Guid.NewGuid(), "t", "b", 0, null)).IsValid);
        Assert.False(fallback.Validate(new AddContractClauseFallbackCommand(Guid.NewGuid(), "t", "b", 51, null)).IsValid);
        Assert.True(fallback.Validate(new AddContractClauseFallbackCommand(Guid.NewGuid(), "t", "b", 50, true)).IsValid);
        Assert.True(fallback.Validate(new AddContractClauseFallbackCommand(Guid.NewGuid(), "t", "b", null, null)).IsValid);
    }

    private ContractAuthoringCatalogue Catalogue() =>
        new(_clauses, _versions, _fallbacks, new InMemoryRepository<SupplierContract>(), new PendingServiceContractLookup());

    private AddContractClauseVersionCommandHandler AddVersionHandler() => new(Catalogue(), _clauses, _versions, _unitOfWork.Object);

    private TransitionContractClauseCommandHandler TransitionHandler() => new(Catalogue(), _clauses, _unitOfWork.Object);

    private AddContractClauseFallbackCommandHandler FallbackHandler() => new(Catalogue(), _fallbacks, _unitOfWork.Object);

    private ContractClause AddClause(string code = "LIAB")
    {
        var clause = new ContractClause(code, "Liability", "Cat");
        _clauses.Items.Add(clause);
        return clause;
    }

    private void AddVersion(ContractClause clause, int number, string body) =>
        _versions.Items.Add(new ContractClauseVersion(clause.Id, number, body, null));

    private ContractClauseFallback AddFallback(ContractClause clause, int rank, string title)
    {
        var fallback = new ContractClauseFallback(clause.Id, rank, title, "Body", requiresApproval: false);
        _fallbacks.Items.Add(fallback);
        return fallback;
    }
}
