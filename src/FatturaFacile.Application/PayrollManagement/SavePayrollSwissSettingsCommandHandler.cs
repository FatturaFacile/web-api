// <copyright file="SavePayrollSwissSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SavePayrollSwissSettingsCommand"/>.</summary>
/// <param name="settings">The Swiss payroll settings.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePayrollSwissSettingsCommandHandler(IRepository<PayrollSwissSettings> settings, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SavePayrollSwissSettingsCommand, PayrollSwissSettingsDto>
{
    /// <inheritdoc/>
    public Task<PayrollSwissSettingsDto> Handle(SavePayrollSwissSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollSwissSettingsDto> HandleCoreAsync(SavePayrollSwissSettingsCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var existing = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollSwissSettings();
        PayrollSettingsRules.ApplyNumber(request.AhvEmployeeRatePercent, v => row.AhvEmployeeRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.AhvEmployerRatePercent, v => row.AhvEmployerRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.AhvAdministrationCostPercent, v => row.AhvAdministrationCostPercent = v);
        PayrollSettingsRules.ApplyNumber(request.AlvEmployeeRatePercent, v => row.AlvEmployeeRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.AlvEmployerRatePercent, v => row.AlvEmployerRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.AlvAnnualCeiling, v => row.AlvAnnualCeiling = v);
        PayrollSettingsRules.ApplyNumber(request.UvgAnnualCeiling, v => row.UvgAnnualCeiling = v);
        PayrollSettingsRules.ApplyNumber(request.NbuEmployeeRatePercent, v => row.NbuEmployeeRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.BuEmployerRatePercent, v => row.BuEmployerRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.KtgEmployeeRatePercent, v => row.KtgEmployeeRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.KtgEmployerRatePercent, v => row.KtgEmployerRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.FakEmployerRatePercent, v => row.FakEmployerRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.BvgEmployerSharePercent, v => row.BvgEmployerSharePercent = v);
        PayrollSettingsRules.ApplyNumber(request.BvgRiskRatePercent, v => row.BvgRiskRatePercent = v);
        PayrollSettingsRules.ApplyNumber(request.PensionerAllowanceMonthly, v => row.PensionerAllowanceMonthly = v);
        PayrollSettingsRules.ApplyText(request.DefaultWorkCanton, v => row.DefaultCanton = v!);
        PayrollSettingsRules.ApplyText(request.AhvMemberNumber, v => row.AhvMemberNumber = v);
        PayrollSettingsRules.ApplyText(request.UvgInsurer, v => row.UvgInsurer = v);
        PayrollSettingsRules.ApplyText(request.BvgInsurer, v => row.BvgInsurer = v);
        if (request.WithholdingDebtorNumbers.HasValue)
        {
            row.WithholdingDebtorNumbers = PayrollStringList.Write(request.WithholdingDebtorNumbers.Value ?? []);
        }

        if (existing is null)
        {
            row.AssignTenant(tenantId);
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(row);
        }

        return mapper.Map<PayrollSwissSettingsDto>(row);
    }
}
