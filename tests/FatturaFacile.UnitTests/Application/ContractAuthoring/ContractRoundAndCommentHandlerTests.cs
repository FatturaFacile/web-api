// <copyright file="ContractRoundAndCommentHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Comments;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Rounds;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractRoundAndCommentHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly DateTime Now = new(2027, 5, 1, 12, 0, 0, DateTimeKind.Utc);
    private readonly InMemoryRepository<ContractNegotiationRound> _rounds = new();
    private readonly InMemoryRepository<ContractComment> _comments = new();
    private readonly InMemoryRepository<SupplierContract> _supplierContracts = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IServiceContractLookup> _serviceContracts = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ContractRoundAndCommentHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
    }

    [Fact]
    public async Task Open_NumbersTheRounds_AndOneRoundIsOpenAtATime()
    {
        var contract = AddSupplierContract();
        var handler = OpenHandler();

        var first = await handler.Handle(new OpenContractRoundCommand(ContractKinds.Supplier, contract.Id, "Kick-off"), CancellationToken.None);
        var open = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new OpenContractRoundCommand(ContractKinds.Supplier, contract.Id, null), CancellationToken.None));
        _rounds.Items.Single().Close(ContractRoundOutcomes.Countered, null, Now);
        var second = await handler.Handle(new OpenContractRoundCommand(ContractKinds.Supplier, contract.Id, null), CancellationToken.None);

        Assert.Equal((1, "open", "Kick-off", (Guid?)User), (first.RoundNo, first.Status, first.Summary, first.OpenedBy));
        Assert.Equal(ContractAuthoringErrors.RoundOpenCode, open.Code);
        Assert.Equal(2, second.RoundNo);
    }

    [Fact]
    public async Task Open_NeedsAnExistingContract()
    {
        var supplier = await Assert.ThrowsAsync<EntityNotFoundException>(() => OpenHandler().Handle(new OpenContractRoundCommand(ContractKinds.Supplier, Guid.NewGuid(), null), CancellationToken.None));
        var customer = await Assert.ThrowsAsync<EntityNotFoundException>(() => OpenHandler().Handle(new OpenContractRoundCommand(ContractKinds.Customer, Guid.NewGuid(), null), CancellationToken.None));

        Assert.Equal("clm_contract_not_found", supplier.Code);
        Assert.Equal("clm_contract_not_found", customer.Code);
        Assert.Empty(_rounds.Added);
    }

    [Fact]
    public async Task Open_ForACustomerContract_AsksTheServiceContractLookup()
    {
        var id = Guid.NewGuid();
        _ = _serviceContracts.Setup(s => s.ExistsAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var round = await OpenHandler().Handle(new OpenContractRoundCommand(ContractKinds.Customer, id, null), CancellationToken.None);

        Assert.Equal((ContractKinds.Customer, id), (round.ContractKind, round.ContractId));
    }

    [Fact]
    public async Task List_ReturnsTheRoundsOfTheContract_LatestFirst()
    {
        var contract = AddSupplierContract();
        var other = AddSupplierContract("OTHER");
        _rounds.Items.Add(new ContractNegotiationRound(ContractKinds.Supplier, contract.Id, 1, null, null));
        _rounds.Items.Add(new ContractNegotiationRound(ContractKinds.Supplier, contract.Id, 2, null, null));
        _rounds.Items.Add(new ContractNegotiationRound(ContractKinds.Supplier, other.Id, 1, null, null));
        _rounds.Items.Add(new ContractNegotiationRound(ContractKinds.Customer, contract.Id, 9, null, null));

        var rounds = await new ListContractRoundsQueryHandler(Catalogue(), _rounds).Handle(new ListContractRoundsQuery(ContractKinds.Supplier, contract.Id), CancellationToken.None);

        Assert.Equal("2,1", string.Join(',', rounds.Select(r => r.RoundNo)));
    }

    [Fact]
    public Task List_OfAnUnknownContract_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => new ListContractRoundsQueryHandler(Catalogue(), _rounds).Handle(new ListContractRoundsQuery(ContractKinds.Customer, Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Resolve_StampsTheComment_AndRefusesASecondResolution()
    {
        var comment = new ContractComment(Guid.NewGuid(), null, 3, "Reword");
        _comments.Items.Add(comment);
        var handler = new ResolveContractCommentCommandHandler(_comments, _user.Object, _calendar.Object, _unitOfWork.Object);

        var resolved = await handler.Handle(new ResolveContractCommentCommand(comment.Id), CancellationToken.None);
        var again = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new ResolveContractCommentCommand(comment.Id), CancellationToken.None));

        Assert.Equal(("resolved", (Guid?)User, (DateTime?)Now), (resolved.Status, resolved.ResolvedBy, resolved.ResolvedAt));
        Assert.Equal(ContractAuthoringErrors.CommentResolvedCode, again.Code);
        Assert.Contains(comment, _comments.Updated);
    }

    [Fact]
    public async Task Resolve_AnUnknownComment_IsNotFound()
    {
        var handler = new ResolveContractCommentCommandHandler(_comments, _user.Object, _calendar.Object, _unitOfWork.Object);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ResolveContractCommentCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.CommentNotFoundCode, error.Code);
    }

    [Fact]
    public async Task ThePendingServiceContractLookup_KnowsNoContract() =>
        Assert.False(await new PendingServiceContractLookup().ExistsAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public void TheRoundSummaryValidator_LimitsTheText()
    {
        var validator = new OpenContractRoundCommandValidator();

        Assert.True(validator.Validate(new OpenContractRoundCommand("supplier", Guid.NewGuid(), null)).IsValid);
        Assert.True(validator.Validate(new OpenContractRoundCommand("supplier", Guid.NewGuid(), new string('s', ContractNegotiationRound.SummaryMaxLength))).IsValid);
        Assert.False(validator.Validate(new OpenContractRoundCommand("supplier", Guid.NewGuid(), new string('s', ContractNegotiationRound.SummaryMaxLength + 1))).IsValid);
    }

    private ContractAuthoringCatalogue Catalogue() =>
        new(new InMemoryRepository<ContractClause>(), new InMemoryRepository<ContractClauseVersion>(), new InMemoryRepository<ContractClauseFallback>(), _supplierContracts, _serviceContracts.Object);

    private OpenContractRoundCommandHandler OpenHandler() => new(Catalogue(), _rounds, _user.Object, _unitOfWork.Object);

    private SupplierContract AddSupplierContract(string number = "C-1")
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var contract = new SupplierContract(Guid.NewGuid(), number, "Master agreement", SupplierContractTypes.Framework, today, today.AddDays(100));
        _supplierContracts.Items.Add(contract);
        return contract;
    }
}
