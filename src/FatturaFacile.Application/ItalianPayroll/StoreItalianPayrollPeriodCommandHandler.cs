// <copyright file="StoreItalianPayrollPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="StoreItalianPayrollPeriodCommand"/>.</summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StoreItalianPayrollPeriodCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    ITenantProvider tenant,
    IMapper mapper)
    : IRequestHandler<StoreItalianPayrollPeriodCommand, ItalianPayrollPeriodSaved>
{
    /// <inheritdoc/>
    public Task<ItalianPayrollPeriodSaved> Handle(StoreItalianPayrollPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianPayrollPeriodSaved> HandleCoreAsync(StoreItalianPayrollPeriodCommand request, CancellationToken cancellationToken)
    {
        var legalEntity = request.LegalEntityId;
        var year = request.Year!.Value;
        var month = request.Month!.Value;
        var existing = (await periods.ListAsync(p => p.LegalEntityId == legalEntity && p.Year == year && p.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            var imported = await imports.AnyAsync(i => i.PayrollPeriodId == existing.Id, cancellationToken).ConfigureAwait(false);
            return new ItalianPayrollPeriodSaved(mapper.Map<ItalianPayrollPeriodDto>(existing) with { AccountingImported = imported }, Created: false);
        }

        var period = new ItalianPayrollPeriod
        {
            LegalEntityId = legalEntity,
            Year = year,
            Month = month,
            IncludeTredicesima = request.IncludeTredicesima ?? false,
            IncludeQuattordicesima = request.IncludeQuattordicesima ?? false,
        };
        period.AssignTenant(tenant.TenantId);
        await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        return new ItalianPayrollPeriodSaved(mapper.Map<ItalianPayrollPeriodDto>(period), Created: true);
    }
}
