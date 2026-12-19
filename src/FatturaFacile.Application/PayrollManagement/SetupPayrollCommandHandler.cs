// <copyright file="SetupPayrollCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SetupPayrollCommand"/>.</summary>
/// <param name="settings">The Swiss payroll settings.</param>
/// <param name="tenant">The current company.</param>
public sealed class SetupPayrollCommandHandler(IRepository<PayrollSwissSettings> settings, ITenantProvider tenant)
    : IRequestHandler<SetupPayrollCommand, PayrollSetupDto>
{
    /// <inheritdoc/>
    public Task<PayrollSetupDto> Handle(SetupPayrollCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PayrollSetupDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        if ((await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).Count > 0)
        {
            return new PayrollSetupDto(Changed: false);
        }

        var row = new PayrollSwissSettings();
        row.AssignTenant(tenantId);
        await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return new PayrollSetupDto(Changed: true);
    }
}
