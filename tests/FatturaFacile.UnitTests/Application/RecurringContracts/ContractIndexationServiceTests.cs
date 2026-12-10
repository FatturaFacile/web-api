// <copyright file="ContractIndexationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.RecurringContracts.Indexation;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// How a published index rate is applied to the prices of a contract, and the handler that saves it.
/// </summary>
public sealed class ContractIndexationServiceTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    private readonly Mock<IRepository<RecurringContractLine>> _lines = new();
    private readonly Mock<IRepository<ContractIndexationClause>> _clauses = new();
    private readonly Mock<IRepository<ContractIndexationLog>> _logs = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IRepository<RecurringContract>> _contracts = new();
    private readonly Mock<IRepository<PriceIndexRate>> _rates = new();
    private readonly RecurringContract _contract = new(Guid.NewGuid(), "CTR-1", "Maintenance", "maintenance", new DateOnly(2026, 1, 1), "CHF");
    private readonly Guid _userId = Guid.NewGuid();
    private readonly List<ContractIndexationLog> _addedLogs = [];
    private readonly ContractIndexationService _service;

    public ContractIndexationServiceTests()
    {
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
        _ = _user.SetupGet(u => u.UserId).Returns(_userId);
        _ = _logs.Setup(r => r.AddAsync(It.IsAny<ContractIndexationLog>(), It.IsAny<CancellationToken>()))
            .Callback<ContractIndexationLog, CancellationToken>((log, _) => _addedLogs.Add(log))
            .Returns(Task.CompletedTask);
        _ = _contracts.Setup(r => r.GetByIdAsync(_contract.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_contract);
        _service = new ContractIndexationService(_lines.Object, _clauses.Object, _logs.Object, _calendar.Object, _user.Object);
    }

    [Fact]
    public async Task Apply_RepricesTheLines_MovesTheClauseAndLogsTheChange()
    {
        var clause = Clause("istat_foi", 100m);
        var plain = Line(1m, 100m, 0m);
        var taxed = Line(2m, 50m, 7.7m);
        Seed(clause, plain, taxed);

        var log = await _service.ApplyAsync(_contract, Rate("istat_foi", "2026-02", 103m), CancellationToken.None);

        Assert.Equal(103m, plain.UnitPrice);
        Assert.Equal(51.5m, taxed.UnitPrice);
        _lines.Verify(r => r.Update(plain), Times.Once);
        _lines.Verify(r => r.Update(taxed), Times.Once);
        Assert.Equal(103m, clause.BaseIndexValue);
        Assert.Equal("2026-02", clause.BaseIndexPeriod);
        Assert.Equal(new DateOnly(2028, 1, 1), clause.NextAdjustmentDate);
        Assert.Equal(Now, clause.LastAdjustedAt);
        _clauses.Verify(r => r.Update(clause), Times.Once);
        Assert.Same(log, Assert.Single(_addedLogs));
        Assert.Equal(_contract.Id, log.RecurringContractId);
        Assert.Equal(clause.Id, log.ClauseId);
        Assert.Equal("2026-01", log.PeriodFrom);
        Assert.Equal("2026-02", log.PeriodTo);
        Assert.Equal(100m, log.OldIndexValue);
        Assert.Equal(103m, log.NewIndexValue);
        Assert.Equal(3m, log.RawDeltaPercent);
        Assert.Equal(3m, log.AppliedDeltaPercent);
        Assert.Equal(207.7m, log.OldRecurringTotal);
        Assert.Equal(213.931m, log.NewRecurringTotal);
        Assert.Equal(Now, log.AppliedAt);
        Assert.Equal(_userId, log.AppliedByUserId);
    }

    [Fact]
    public async Task Apply_WithoutAClause_IsRefused()
    {
        Seed(clause: null, Line(1m, 100m, 0m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _service.ApplyAsync(_contract, Rate("istat_foi", "2026-02", 103m), CancellationToken.None));

        Assert.Equal("Contract CTR-1 has no active indexation clause.", Assert.Single(error.Errors[ContractIndexationService.ClauseField]));
        Assert.Empty(_addedLogs);
    }

    [Fact]
    public async Task Apply_OfARateOfAnotherIndex_IsRefused()
    {
        Seed(Clause("istat_foi", 100m), Line(1m, 100m, 0m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _service.ApplyAsync(_contract, Rate("swiss_ipc", "2026-02", 103m), CancellationToken.None));

        Assert.Equal("Index type mismatch: clause uses istat_foi, rate provides swiss_ipc.", Assert.Single(error.Errors[ContractIndexationService.RateField]));
        Assert.Empty(_addedLogs);
    }

    [Fact]
    public async Task Apply_WithABaseOfZero_IsRefused()
    {
        Seed(Clause("istat_foi", 0m), Line(1m, 100m, 0m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _service.ApplyAsync(_contract, Rate("istat_foi", "2026-02", 103m), CancellationToken.None));

        Assert.Equal("Base index value must be greater than zero.", Assert.Single(error.Errors[ContractIndexationService.ClauseField]));
    }

    [Fact]
    public async Task Handler_SavesAndReturnsTheLog()
    {
        var rate = Rate("istat_foi", "2026-02", 103m);
        _ = _rates.Setup(r => r.GetByIdAsync(rate.Id, It.IsAny<CancellationToken>())).ReturnsAsync(rate);
        Seed(Clause("istat_foi", 100m), Line(1m, 100m, 0m));
        var handler = new ApplyContractIndexationCommandHandler(new RecurringContractCatalogue(_contracts.Object), _rates.Object, _service, _unitOfWork.Object);

        var dto = await handler.Handle(new ApplyContractIndexationCommand(_contract.Id) { PriceIndexRateId = new Optional<Guid?>(rate.Id) }, CancellationToken.None);

        Assert.Equal("3.0000", dto.AppliedDeltaPercent);
        Assert.Equal("100.0000", dto.OldRecurringTotal);
        Assert.Equal("103.0000", dto.NewRecurringTotal);
        Assert.Equal(_userId, dto.AppliedByUserId);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handler_WithAMissingRate_IsNotFound()
    {
        var handler = new ApplyContractIndexationCommandHandler(new RecurringContractCatalogue(_contracts.Object), _rates.Object, _service, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ApplyContractIndexationCommand(_contract.Id) { PriceIndexRateId = new Optional<Guid?>(Guid.NewGuid()) }, CancellationToken.None));
    }

    private static PriceIndexRate Rate(string type, string period, decimal value) => new(type, period, value);

    private ContractIndexationClause Clause(string type, decimal baseValue) => new(_contract.Id, type, baseValue, "2026-01", new DateOnly(2027, 1, 1));

    private RecurringContractLine Line(decimal quantity, decimal price, decimal tax)
    {
        var line = new RecurringContractLine(_contract.Id, "Support", quantity, price);
        line.Configure(productId: null, sortOrder: 0, discountPercent: 0m, vatRateId: null, tax, ProrationModes.None);
        return line;
    }

    private void Seed(ContractIndexationClause? clause, params RecurringContractLine[] lines)
    {
        _ = _lines.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContractLine, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(lines);
        IReadOnlyList<ContractIndexationClause> found = clause is null ? [] : [clause];
        _ = _clauses.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ContractIndexationClause, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(found);
    }
}
