// <copyright file="LifecycleHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.RecurringContracts.Lifecycle;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The lifecycle actions of a recurring contract: activate, suspend, cancel and renew.
/// </summary>
public sealed class LifecycleHandlerTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    private readonly Mock<IRepository<RecurringContract>> _contracts = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly RecurringContractCatalogue _catalogue;
    private readonly RecurringContractPresenter _presenter;
    private readonly RecurringContract _contract = new(Guid.NewGuid(), "CTR-1", "Maintenance", "maintenance", new DateOnly(2026, 1, 1), "CHF");

    public LifecycleHandlerTests()
    {
        _ = _contracts.Setup(r => r.GetByIdAsync(_contract.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_contract);
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
        _ = _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(DateOnly.FromDateTime(Now));
        _catalogue = new RecurringContractCatalogue(_contracts.Object);
        _presenter = new RecurringContractPresenter(Empty<RecurringContractLine>(), Empty<ContractIndexationClause>(), Empty<ContractIndexationLog>(), Empty<Contact>());
    }

    [Fact]
    public async Task Activate_MovesTheContractToActive()
    {
        var handler = new ActivateRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _unitOfWork.Object);

        var dto = await handler.Handle(new ActivateRecurringContractCommand(_contract.Id), CancellationToken.None);

        Assert.Equal(RecurringContractStatuses.Active, dto.Status);
        Assert.Equal(RecurringContractStatuses.Active, _contract.Status);
        _contracts.Verify(r => r.Update(_contract), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Activate_OfAnUnknownContract_IsNotFound()
    {
        var handler = new ActivateRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ActivateRecurringContractCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Suspend_MovesTheContractToSuspended()
    {
        _contract.SetStatus(RecurringContractStatuses.Active);
        var handler = new SuspendRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _unitOfWork.Object);

        var dto = await handler.Handle(new SuspendRecurringContractCommand(_contract.Id), CancellationToken.None);

        Assert.Equal(RecurringContractStatuses.Suspended, dto.Status);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Suspend_OfAnUnknownContract_IsNotFound()
    {
        var handler = new SuspendRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SuspendRecurringContractCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Cancel_KeepsTheReasonAndTheTime()
    {
        var handler = new CancelRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);
        var command = new CancelRecurringContractCommand(_contract.Id) { CancellationReason = new Optional<string?>("Customer left") };

        var dto = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(RecurringContractStatuses.Cancelled, dto.Status);
        Assert.Equal("Customer left", dto.CancellationReason);
        Assert.Equal(Now, dto.CancelledAt);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Cancel_WithoutAReason_StoresNone()
    {
        var handler = new CancelRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);

        var dto = await handler.Handle(new CancelRecurringContractCommand(_contract.Id), CancellationToken.None);

        Assert.Null(dto.CancellationReason);
        Assert.Equal(Now, dto.CancelledAt);
    }

    [Fact]
    public async Task Cancel_OfAnUnknownContract_IsNotFound()
    {
        var handler = new CancelRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new CancelRecurringContractCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Renew_AddsTheRequestedMonthsToTheEnd()
    {
        _contract.SetTerm(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        _contract.SetStatus(RecurringContractStatuses.Expired);
        var handler = new RenewRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);
        var command = new RenewRecurringContractCommand(_contract.Id) { RenewalMonths = new Optional<int?>(1) };

        var dto = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 2, 28), dto.EndDate);
        Assert.Equal(RecurringContractStatuses.Active, dto.Status);
    }

    [Fact]
    public async Task Renew_WithoutMonths_UsesTheRenewalPeriodOfTheContract()
    {
        _contract.SetTerm(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        _contract.SetRenewal(autoRenew: true, months: 6, noticeDays: 30);
        var handler = new RenewRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);

        var dto = await handler.Handle(new RenewRecurringContractCommand(_contract.Id), CancellationToken.None);

        Assert.Equal(new DateOnly(2027, 6, 30), dto.EndDate);
    }

    [Fact]
    public async Task Renew_OfAnEvergreenContractWithoutAPeriod_AddsTwelveMonthsToToday()
    {
        var handler = new RenewRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);

        var dto = await handler.Handle(new RenewRecurringContractCommand(_contract.Id), CancellationToken.None);

        Assert.Equal(new DateOnly(2027, 6, 15), dto.EndDate);
        Assert.Equal(RecurringContractStatuses.Active, dto.Status);
    }

    [Fact]
    public async Task Renew_OfAnUnknownContract_IsNotFound()
    {
        var handler = new RenewRecurringContractCommandHandler(_catalogue, _contracts.Object, _presenter, _calendar.Object, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RenewRecurringContractCommand(Guid.NewGuid()), CancellationToken.None));
    }

    private static IRepository<T> Empty<T>()
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        return repository.Object;
    }
}
