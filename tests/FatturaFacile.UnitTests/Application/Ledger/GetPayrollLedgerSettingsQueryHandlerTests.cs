// <copyright file="GetPayrollLedgerSettingsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetPayrollLedgerSettingsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.AddMembership(TenantRoles.AccountantReadonly);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new GetPayrollLedgerSettingsQuery(), CancellationToken.None));

        Assert.Equal(LedgerSettingsErrors.AccountingRoleRequired, error.Code);
    }

    [Fact]
    public async Task Handle_ATenantThatNeverSavedTheSettings_GetsEmptyOnes()
    {
        _ = _harness.AddMembership(TenantRoles.Accountant);

        var dto = await CreateHandler().Handle(new GetPayrollLedgerSettingsQuery(), CancellationToken.None);

        Assert.Null(dto.Id);
        Assert.Equal(_harness.Tenant.Id, dto.TenantId);
        Assert.Null(dto.SalaryExpenseAccountId);
        Assert.Null(dto.WageTypeAccounts);
    }

    [Fact]
    public async Task Handle_ReturnsTheSavedSettings()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        var salary = Guid.NewGuid();
        var setting = new PayrollLedgerSetting();
        setting.AssignTenant(_harness.Tenant.Id);
        setting.SetAccount(PayrollAccountFields.SalaryExpense, salary);
        _harness.PayrollSettings.Items.Add(setting);

        var dto = await CreateHandler().Handle(new GetPayrollLedgerSettingsQuery(), CancellationToken.None);

        Assert.Equal((setting.Id, salary), (dto.Id, dto.SalaryExpenseAccountId));
    }

    private GetPayrollLedgerSettingsQueryHandler CreateHandler() => new(_harness.PayrollSettings, _harness.Access, _harness.TenantProvider.Object);
}
