// <copyright file="SetupPayrollCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SetupPayrollCommand"/>.</summary>
/// <param name="settings">The Swiss payroll settings.</param>
/// <param name="wageTypes">The wage types.</param>
/// <param name="tenant">The current company.</param>
public sealed class SetupPayrollCommandHandler(IRepository<PayrollSwissSettings> settings, IRepository<PayrollWageTypeRecord> wageTypes, ITenantProvider tenant)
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
        var changed = false;
        if ((await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).Count == 0)
        {
            var row = new PayrollSwissSettings();
            row.AssignTenant(tenantId);
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
            changed = true;
        }

        var known = (await wageTypes.ListAsync(w => w.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).Select(w => w.Code).ToHashSet(StringComparer.Ordinal);
        foreach (var standard in SwissWageTypeCatalog.Create().Where(w => !known.Contains(w.Code)))
        {
            var wageType = new PayrollWageTypeRecord
            {
                Code = standard.Code,
                Name = standard.Name,
                Kind = standard.Kind,
                SubjectToAhv = standard.SubjectToAhv,
                SubjectToAlv = standard.SubjectToAlv,
                SubjectToUvg = standard.SubjectToUvg,
                SubjectToKtg = standard.SubjectToKtg,
                SubjectToBvg = standard.SubjectToBvg,
                SubjectToWithholdingTax = standard.SubjectToWithholdingTax,
                IsIrregular = standard.IsIrregular,
                CertificateBox = standard.CertificateBox,
                SortOrder = standard.SortOrder,
                IsSystem = standard.IsSystem,
                IsActive = standard.IsActive,
            };
            wageType.AssignTenant(tenantId);
            await wageTypes.AddAsync(wageType, cancellationToken).ConfigureAwait(false);
            changed = true;
        }

        return new PayrollSetupDto(Changed: changed);
    }
}
