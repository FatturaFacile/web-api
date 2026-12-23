// <copyright file="PayrollRecordHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Features.Payroll.Commands;
using FatturaFacile.Application.Features.Payroll.Queries;
using FatturaFacile.Application.Features.Payroll.Records;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Domain.Entities;
using AppRepository = FatturaFacile.Application.Common.Interfaces.IRepository<FatturaFacile.Domain.Entities.Payslip>;
using AppUnitOfWork = FatturaFacile.Application.Common.Interfaces.IUnitOfWork;

namespace FatturaFacile.UnitTests.Payroll;

/// <summary>The payroll record requests of the employees, absences and children.</summary>
public sealed class PayrollRecordHandlerTests
{
    private readonly Mock<IPayrollEmployeeStore> _store = new();

    [Fact]
    public async Task Employee_QueryAppliesTheFilterAndSaveDelegates()
    {
        _ = _store.Setup(s => s.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync([new PayrollEmployee { FirstName = "a" }, new PayrollEmployee { FirstName = "b" }]);
        var handler = new PayrollEmployeeRecordHandler(_store.Object, Payslips());

        Assert.Equal("b", Assert.Single(await handler.Handle(new GetPayrollRecordsQuery<PayrollEmployee>(e => e.FirstName == "b"), default)).FirstName);
        Assert.Equal(2, (await handler.Handle(new GetPayrollRecordsQuery<PayrollEmployee>(), default)).Count);

        var record = new PayrollEmployee();
        _ = await handler.Handle(new SavePayrollRecordCommand<PayrollEmployee>(record), default);
        _store.Verify(s => s.SaveAsync(record, It.IsAny<CancellationToken>()));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(new SavePayrollRecordCommand<PayrollEmployee>(null!), default));
    }

    [Fact]
    public async Task Employee_DeleteIsRefusedWhenPayslipsExist()
    {
        var handler = new PayrollEmployeeRecordHandler(_store.Object, Payslips(new Payslip()));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new DeletePayrollRecordCommand<PayrollEmployee>(Guid.NewGuid()), default));
    }

    [Fact]
    public async Task Employee_DeleteDelegatesWithoutPayslips()
    {
        var id = Guid.NewGuid();
        _ = _store.Setup(s => s.DeleteAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new PayrollEmployeeRecordHandler(_store.Object, Payslips());

        Assert.True(await handler.Handle(new DeletePayrollRecordCommand<PayrollEmployee>(id), default));
    }

    [Fact]
    public async Task Absence_RequestsDelegate()
    {
        _ = _store.Setup(s => s.ListAbsencesAsync(It.IsAny<CancellationToken>())).ReturnsAsync([new PayrollAbsenceRecord()]);
        var handler = new PayrollAbsenceRecordHandler(_store.Object);
        var record = new PayrollAbsenceRecord();
        var id = Guid.NewGuid();

        Assert.Single(await handler.Handle(new GetPayrollRecordsQuery<PayrollAbsenceRecord>(), default));
        _ = await handler.Handle(new SavePayrollRecordCommand<PayrollAbsenceRecord>(record), default);
        _ = await handler.Handle(new DeletePayrollRecordCommand<PayrollAbsenceRecord>(id), default);

        _store.Verify(s => s.SaveAbsenceAsync(record, It.IsAny<CancellationToken>()));
        _store.Verify(s => s.DeleteAbsenceAsync(id, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task Child_RequestsDelegate()
    {
        _ = _store.Setup(s => s.ListChildrenAsync(It.IsAny<CancellationToken>())).ReturnsAsync([new PayrollChildRecord()]);
        var handler = new PayrollChildRecordHandler(_store.Object);
        var record = new PayrollChildRecord();
        var id = Guid.NewGuid();

        Assert.Single(await handler.Handle(new GetPayrollRecordsQuery<PayrollChildRecord>(), default));
        _ = await handler.Handle(new SavePayrollRecordCommand<PayrollChildRecord>(record), default);
        _ = await handler.Handle(new DeletePayrollRecordCommand<PayrollChildRecord>(id), default);

        _store.Verify(s => s.SaveChildAsync(record, It.IsAny<CancellationToken>()));
        _store.Verify(s => s.DeleteChildAsync(id, It.IsAny<CancellationToken>()));
    }

    private static AppUnitOfWork Payslips(params Payslip[] rows)
    {
        var repository = new Mock<AppRepository>();
        _ = repository.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Payslip, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([.. rows]);
        var unitOfWork = new Mock<AppUnitOfWork>();
        _ = unitOfWork.Setup(u => u.Repository<Payslip>()).Returns(repository.Object);
        return unitOfWork.Object;
    }
}
