// <copyright file="F24PrefillServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Application.Payroll.Italian;
using FatturaFacile.Application.Treasury.F24;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using AppUnitOfWork = FatturaFacile.Application.Common.Interfaces.IUnitOfWork;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The F24 prefill from the VAT settlement, the withholding taxes and the payroll.</summary>
public sealed class F24PrefillServiceTests
{
    [Fact]
    public async Task ForMonth_ProposesTheLinesOfTheMonthBefore()
    {
        var vat = new VatSettlement(VatPeriodicities.Monthly, 2026, 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "IT", "EUR", null);
        vat.ApplyCalculation(new VatSettlementFigures { PayableAmount = 110m }, null);
        var quarter = new VatSettlement(VatPeriodicities.Quarterly, 2025, 4, new DateOnly(2025, 10, 1), new DateOnly(2026, 1, 31), "IT", "EUR", null);
        quarter.ApplyCalculation(new VatSettlementFigures { PayableAmount = 5m }, null);
        var below = new VatSettlement(VatPeriodicities.Monthly, 2026, 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "IT", "EUR", null);
        below.ApplyCalculation(new VatSettlementFigures { PayableAmount = 3m, BelowMinimumPayment = true }, null);
        var withholding = new WithholdingSettlement(2026, 1, "EUR");
        var line = new WithholdingSettlementLine(withholding.Id, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "A1", new DateOnly(2026, 1, 5), "RT01", new WithholdingLineAmounts(null, "1040", 1000m, 1000m, 20m, 200m, false));
        var employee = Guid.NewGuid();
        var slip = new Payslip { Year = 2026, Month = 1, EmployeeId = employee };
        var payslipLines = new[]
        {
            Pay(slip, ItalianWageCodes.Irpef, -300m),
            Pay(slip, ItalianWageCodes.RegionalSurcharge, -20m),
            Pay(slip, ItalianWageCodes.MunicipalSurcharge, -10m),
            Pay(slip, ItalianWageCodes.InpsEmployee, -90m),
            Pay(slip, ItalianWageCodes.InpsEmployer, 250m),
        };
        var service = Service(
            [vat, quarter, below],
            [withholding],
            [line],
            Payroll([slip], payslipLines, new ItalianPayrollSettings { InpsOfficeCode = "4900", InpsCompanyNumber = "123" }));

        var proposal = await service.ForMonthAsync(2026, 2, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 2, 16), proposal.DueDate);
        Assert.Equal(["6001", "6034", "1040", "1001", "3802", "3848", "DM10"], proposal.Lines.Select(l => l.TaxCode));
        Assert.Equal(985m, proposal.Total);
        Assert.Equal(("0001", "2026", vat.Id), (proposal.Lines[0].Installment, proposal.Lines[0].ReferenceYear, proposal.Lines[0].SourceId));
        Assert.Equal(("4900", "123", "012026"), (proposal.Lines[^1].InstitutionCode, proposal.Lines[^1].ReferenceNumber, proposal.Lines[^1].ReferencePeriod));
        Assert.Equal("2025", proposal.Lines[4].ReferenceYear);
    }

    [Fact]
    public async Task ForMonth_IsEmptyWithoutSources()
    {
        var annual = new VatSettlement(VatPeriodicities.Semiannual, 2026, 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 6, 30), "IT", "EUR", null);
        var service = Service([annual], [], [], Payroll([], [], null));

        var proposal = await service.ForMonthAsync(2026, 7, CancellationToken.None);

        Assert.Empty(proposal.Lines);
        Assert.Equal(0m, proposal.Total);
    }

    private static PayslipLine Pay(Payslip slip, string code, decimal amount) => new() { PayslipId = slip.Id, WageTypeCode = code, Amount = amount };

    private static F24PrefillService Service(VatSettlement[] vat, WithholdingSettlement[] withholdings, WithholdingSettlementLine[] lines, AppUnitOfWork payroll) =>
        new(Repository(vat), Repository(withholdings), Repository(lines), payroll, Employees());

    private static IRepository<T> Repository<T>(T[] rows)
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<T, bool>>? filter, CancellationToken _) => [.. rows.Where(filter?.Compile() ?? (_ => true))]);
        return repository.Object;
    }

    private static AppUnitOfWork Payroll(Payslip[] payslips, PayslipLine[] lines, ItalianPayrollSettings? settings)
    {
        var unitOfWork = new Mock<AppUnitOfWork>();
        Stub(unitOfWork, payslips);
        Stub(unitOfWork, lines);
        Stub(unitOfWork, settings is null ? [] : new[] { settings });
        return unitOfWork.Object;
    }

    private static IPayrollEmployeeStore Employees()
    {
        var store = new Mock<IPayrollEmployeeStore>();
        _ = store.Setup(s => s.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);
        return store.Object;
    }

    private static void Stub<T>(Mock<AppUnitOfWork> unitOfWork, T[] rows)
        where T : class, FatturaFacile.Domain.Common.IBaseEntity
    {
        var repository = new Mock<FatturaFacile.Application.Common.Interfaces.IRepository<T>>();
        _ = repository.Setup(r => r.FindAsync(It.IsAny<Expression<Func<T, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([.. rows]);
        _ = unitOfWork.Setup(u => u.Repository<T>()).Returns(repository.Object);
    }
}
