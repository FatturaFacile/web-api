// <copyright file="UpdatePayrollLedgerSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Handles <see cref="UpdatePayrollLedgerSettingsCommand"/>: the first update creates the settings of the tenant.
/// </summary>
/// <param name="settings">The payroll settings repository.</param>
/// <param name="access">The accounting access check.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePayrollLedgerSettingsCommandHandler(IRepository<PayrollLedgerSetting> settings, LedgerAccountingAccess access, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePayrollLedgerSettingsCommand, PayrollLedgerSettingsDto>
{
    /// <inheritdoc/>
    public Task<PayrollLedgerSettingsDto> Handle(UpdatePayrollLedgerSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollLedgerSettingsDto> HandleCoreAsync(UpdatePayrollLedgerSettingsCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var existing = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var setting = existing ?? new PayrollLedgerSetting();
        foreach (var (field, accountId) in command.Accounts)
        {
            setting.SetAccount(field, accountId);
        }

        if (command.WageTypeAccounts.HasValue)
        {
            setting.SetWageTypeAccounts(command.WageTypeAccounts.Value);
        }

        if (existing is null)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PayrollLedgerSettingsDto.From(setting, tenants.TenantId);
    }
}
