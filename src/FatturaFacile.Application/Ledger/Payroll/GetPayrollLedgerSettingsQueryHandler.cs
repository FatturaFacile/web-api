// <copyright file="GetPayrollLedgerSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Handles <see cref="GetPayrollLedgerSettingsQuery"/>: a tenant that never saved the settings gets empty ones.
/// </summary>
/// <param name="settings">The payroll settings repository.</param>
/// <param name="access">The accounting access check.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class GetPayrollLedgerSettingsQueryHandler(IRepository<PayrollLedgerSetting> settings, LedgerAccountingAccess access, ITenantProvider tenants)
    : IRequestHandler<GetPayrollLedgerSettingsQuery, PayrollLedgerSettingsDto>
{
    /// <inheritdoc/>
    public Task<PayrollLedgerSettingsDto> Handle(GetPayrollLedgerSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PayrollLedgerSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return PayrollLedgerSettingsDto.From(setting, tenants.TenantId);
    }
}
