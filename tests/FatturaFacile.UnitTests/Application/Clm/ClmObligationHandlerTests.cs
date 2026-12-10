// <copyright file="ClmObligationHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Clm.Obligations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Clm;

public sealed class ClmObligationHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly DateTime Now = new(2027, 2, 1, 9, 0, 0, DateTimeKind.Utc);
    private readonly InMemoryRepository<ClmContractObligation> _obligations = new();
    private readonly InMemoryRepository<ClmContractAgreement> _contracts = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ClmObligationHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
    }

    [Fact]
    public async Task Create_StartsPending_AndTheOwnerDefaultsToTheCaller()
    {
        var contract = AddContract();
        var command = new CreateClmObligationCommand(contract.Id)
        {
            Title = new Optional<string?>("Send the report"),
            ObligationType = new Optional<string?>(ClmObligationTypes.Deliverable),
            DueDate = new Optional<DateOnly?>(new DateOnly(2027, 3, 1)),
            RecurrenceRule = new Optional<string?>("  FREQ=MONTHLY "),
            Description = new Optional<string?>("Monthly"),
        };

        var created = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_obligations.Added);
        Assert.Equal((contract.Id, "Send the report", ClmObligationStatuses.Pending, (Guid?)User, "FREQ=MONTHLY", "Monthly"), (stored.ContractId, stored.Title, stored.Status, stored.OwnerUserId, stored.RecurrenceRule, stored.Description));
        Assert.Equal(stored.Id, created.Id);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_KeepsTheOwnerThatIsSent_AndDropsABlankRule()
    {
        var contract = AddContract();
        var owner = Guid.NewGuid();
        var command = new CreateClmObligationCommand(contract.Id)
        {
            Title = new Optional<string?>("Audit"),
            ObligationType = new Optional<string?>(ClmObligationTypes.AuditRight),
            DueDate = new Optional<DateOnly?>(new DateOnly(2027, 3, 1)),
            OwnerUserId = new Optional<Guid?>(owner),
            RecurrenceRule = new Optional<string?>("  "),
        };

        _ = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_obligations.Added);
        Assert.Equal(owner, stored.OwnerUserId);
        Assert.Null(stored.RecurrenceRule);
    }

    [Fact]
    public async Task Create_ForAnUnknownContract_IsNotFound()
    {
        var command = new CreateClmObligationCommand(Guid.NewGuid());

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Update_ChangesTheFieldsThatAreSent()
    {
        var obligation = AddObligation();
        var owner = Guid.NewGuid();
        var command = new UpdateClmObligationCommand(obligation.Id)
        {
            Title = new Optional<string?>("Renamed"),
            Status = new Optional<string?>(ClmObligationStatuses.InProgress),
            OwnerUserId = new Optional<Guid?>(owner),
        };

        var result = await new UpdateClmObligationCommandHandler(_obligations, _unitOfWork.Object).Handle(command, CancellationToken.None);

        Assert.Equal(("Renamed", ClmObligationStatuses.InProgress, (Guid?)owner), (result.Title, result.Status, result.OwnerUserId));
        Assert.Equal(new DateOnly(2027, 1, 31), result.DueDate);
        Assert.Contains(obligation, _obligations.Updated);
    }

    [Fact]
    public Task Update_OfAnUnknownObligation_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdateClmObligationCommandHandler(_obligations, _unitOfWork.Object).Handle(new UpdateClmObligationCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Complete_ClosesTheObligation_AndSpawnsTheNextOccurrence()
    {
        var obligation = AddObligation("FREQ=MONTHLY");
        var evidence = Guid.NewGuid();

        var result = await CompleteHandler().Handle(new CompleteClmObligationCommand(obligation.Id, evidence, "Sent"), CancellationToken.None);

        Assert.Equal((ClmObligationStatuses.Completed, (DateTime?)Now, (Guid?)User, (Guid?)evidence, "Sent"), (result.Status, result.CompletedAt, result.CompletedByUserId, result.EvidenceDocumentId, result.CompletionNotes));
        var next = Assert.Single(_obligations.Added);
        Assert.Equal(((Guid?)obligation.Id, new DateOnly(2027, 2, 28), ClmObligationStatuses.Pending, "FREQ=MONTHLY"), (next.ParentObligationId, next.DueDate, next.Status, next.RecurrenceRule));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("FREQ=MONTHLY;UNTIL=20270215")]
    [InlineData("not a rule")]
    public async Task Complete_SpawnsNothingWithoutAnOpenRule(string? rule)
    {
        var obligation = AddObligation(rule);

        _ = await CompleteHandler().Handle(new CompleteClmObligationCommand(obligation.Id, null, null), CancellationToken.None);

        Assert.Empty(_obligations.Added);
    }

    [Fact]
    public async Task Complete_AClosedObligation_IsRefused()
    {
        var obligation = AddObligation();
        obligation.Close(ClmObligationStatuses.Waived, Now, null, null, null);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CompleteHandler().Handle(new CompleteClmObligationCommand(obligation.Id, null, null), CancellationToken.None));

        Assert.Equal(ClmErrors.ObligationAlreadyClosedCode, error.Code);
    }

    [Fact]
    public Task Complete_AnUnknownObligation_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CompleteHandler().Handle(new CompleteClmObligationCommand(Guid.NewGuid(), null, null), CancellationToken.None));

    [Fact]
    public async Task Waive_ClosesWithoutSpawning_AndIgnoresEvidence()
    {
        var obligation = AddObligation("FREQ=MONTHLY");

        var result = await WaiveHandler().Handle(new WaiveClmObligationCommand(obligation.Id, "Not needed"), CancellationToken.None);

        Assert.Equal((ClmObligationStatuses.Waived, "Not needed", (Guid?)User, null), (result.Status, result.CompletionNotes, result.CompletedByUserId, result.EvidenceDocumentId));
        Assert.Empty(_obligations.Added);
    }

    [Fact]
    public async Task Waive_RefusesAClosedObligation_AndAnUnknownOne()
    {
        var obligation = AddObligation();
        obligation.Close(ClmObligationStatuses.Completed, Now, null, null, null);

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => WaiveHandler().Handle(new WaiveClmObligationCommand(obligation.Id, null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => WaiveHandler().Handle(new WaiveClmObligationCommand(Guid.NewGuid(), null), CancellationToken.None));
    }

    private static ClmContractAgreement NewContract() => new(new ClmContractTerms(
        null, "CTR-1", "Contract", null, "Customer", null, "Acme", "SalesMsa", new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31), "FixedTerm", null, 30, 100m, "EUR", "None", null, null, "IT_CC", null, false, null));

    private ClmContractAgreement AddContract()
    {
        var contract = NewContract();
        _contracts.Items.Add(contract);
        return contract;
    }

    private ClmContractObligation AddObligation(string? rule = null)
    {
        var obligation = new ClmContractObligation(Guid.NewGuid(), "Deliver", ClmObligationTypes.Deliverable, new DateOnly(2027, 1, 31));
        obligation.Describe(null, rule);
        _obligations.Items.Add(obligation);
        return obligation;
    }

    private CreateClmObligationCommandHandler CreateHandler() =>
        new(new ClmCatalogue(_contracts, new InMemoryRepository<ClmClauseTemplate>(), new InMemoryRepository<ClmLinkedRecord>()), _obligations, _user.Object, _unitOfWork.Object);

    private CompleteClmObligationCommandHandler CompleteHandler() => new(_obligations, _user.Object, _calendar.Object, _unitOfWork.Object);

    private WaiveClmObligationCommandHandler WaiveHandler() => new(_obligations, _user.Object, _calendar.Object, _unitOfWork.Object);
}
