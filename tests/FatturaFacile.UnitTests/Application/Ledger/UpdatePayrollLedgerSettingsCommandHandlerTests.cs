// <copyright file="UpdatePayrollLedgerSettingsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdatePayrollLedgerSettingsCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.AddMembership(TenantRoles.AccountantReadonly);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new UpdatePayrollLedgerSettingsCommand(), CancellationToken.None));

        Assert.Equal(LedgerSettingsErrors.AccountingRoleRequired, error.Code);
        Assert.Empty(_harness.PayrollSettings.Items);
    }

    [Fact]
    public async Task Handle_TheFirstUpdateCreatesTheSettings()
    {
        _ = _harness.AddMembership(TenantRoles.Accountant);
        var salary = Guid.NewGuid();
        var rounding = Guid.NewGuid();
        var command = new UpdatePayrollLedgerSettingsCommand
        {
            Accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal)
            {
                [PayrollAccountFields.SalaryExpense] = salary,
                [PayrollAccountFields.Rounding] = rounding,
            },
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_harness.PayrollSettings.Items);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal((salary, rounding, _harness.Tenant.Id), (dto.SalaryExpenseAccountId, dto.RoundingAccountId, dto.TenantId));
        Assert.Null(dto.EmployerCostAccountId);
        Assert.Null(dto.WageTypeAccounts);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatAreSentAndClearsNullOnes()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        var salary = Guid.NewGuid();
        var tax = Guid.NewGuid();
        var existing = new PayrollLedgerSetting();
        existing.SetAccount(PayrollAccountFields.SalaryExpense, salary);
        existing.SetAccount(PayrollAccountFields.TaxPayable, tax);
        _harness.PayrollSettings.Items.Add(existing);
        var replacement = Guid.NewGuid();

        var dto = await CreateHandler().Handle(
            new UpdatePayrollLedgerSettingsCommand
            {
                Accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal)
                {
                    [PayrollAccountFields.SalaryExpense] = replacement,
                    [PayrollAccountFields.TaxPayable] = null,
                },
            },
            CancellationToken.None);

        Assert.Single(_harness.PayrollSettings.Items);
        Assert.Equal(replacement, dto.SalaryExpenseAccountId);
        Assert.Null(dto.TaxPayableAccountId);
    }

    [Fact]
    public async Task Handle_SetsAndClearsTheWageTypeAccounts()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        var advance = Guid.NewGuid();
        var withMap = new UpdatePayrollLedgerSettingsCommand
        {
            WageTypeAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(new Dictionary<string, Guid?>(StringComparer.Ordinal) { ["ADVANCE"] = advance }),
        };
        var cleared = new UpdatePayrollLedgerSettingsCommand { WageTypeAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(value: null) };

        var set = await CreateHandler().Handle(withMap, CancellationToken.None);
        var untouched = await CreateHandler().Handle(new UpdatePayrollLedgerSettingsCommand(), CancellationToken.None);
        var emptied = await CreateHandler().Handle(cleared, CancellationToken.None);

        Assert.Equal(advance, set.WageTypeAccounts!["ADVANCE"]);
        Assert.Equal(advance, untouched.WageTypeAccounts!["ADVANCE"]);
        Assert.Null(emptied.WageTypeAccounts);
    }

    private UpdatePayrollLedgerSettingsCommandHandler CreateHandler() =>
        new(_harness.PayrollSettings, _harness.Access, _harness.TenantProvider.Object, _harness.UnitOfWork.Object);
}
