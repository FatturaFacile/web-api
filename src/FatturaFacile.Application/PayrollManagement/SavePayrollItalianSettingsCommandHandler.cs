// <copyright file="SavePayrollItalianSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SavePayrollItalianSettingsCommand"/>.</summary>
/// <param name="settings">The Italian payroll settings.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePayrollItalianSettingsCommandHandler(IRepository<PayrollItalianSettings> settings, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SavePayrollItalianSettingsCommand, PayrollItalianSettingsDto>
{
    /// <inheritdoc/>
    public Task<PayrollItalianSettingsDto> Handle(SavePayrollItalianSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollItalianSettingsDto> HandleCoreAsync(SavePayrollItalianSettingsCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var existing = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollItalianSettings();
        PayrollSettingsRules.ApplyText(request.InpsCompanyNumber, v => row.InpsCompanyNumber = v);
        PayrollSettingsRules.ApplyText(request.InpsOfficeCode, v => row.InpsOfficeCode = v);
        PayrollSettingsRules.ApplyText(request.InailCode, v => row.InailCode = v);
        PayrollSettingsRules.ApplyNumber(request.EmployeeInpsRatePercent, v => row.EmployeeInpsRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.EmployerInpsRatePercent, v => row.EmployerInpsRatePercent = v);
        if (existing is null)
        {
            row.AssignTenant(tenantId);
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(row);
        }

        return mapper.Map<PayrollItalianSettingsDto>(row);
    }
}
