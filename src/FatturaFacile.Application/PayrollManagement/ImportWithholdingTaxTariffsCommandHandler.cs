// <copyright file="ImportWithholdingTaxTariffsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ImportWithholdingTaxTariffsCommand"/>.</summary>
/// <param name="tariffs">The tariff rows.</param>
/// <param name="tenant">The current company.</param>
public sealed class ImportWithholdingTaxTariffsCommandHandler(IRepository<PayrollWithholdingTaxTariffRecord> tariffs, ITenantProvider tenant)
    : IRequestHandler<ImportWithholdingTaxTariffsCommand, PayrollTariffImportDto>
{
    /// <inheritdoc/>
    public Task<PayrollTariffImportDto> Handle(ImportWithholdingTaxTariffsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollTariffImportDto> HandleCoreAsync(ImportWithholdingTaxTariffsCommand request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Entities.WithholdingTaxTariff> parsed;
        try
        {
            parsed = WithholdingTaxTariffParser.Parse(request.Content!);
        }
        catch (FormatException)
        {
            throw PayrollErrors.TariffFileInvalid();
        }

        var keys = parsed.Select(r => (r.Canton, ValidFrom: DateOnly.FromDateTime(r.ValidFrom))).ToHashSet();
        var cantons = keys.Select(k => k.Canton).Distinct(StringComparer.Ordinal).ToList();
        var tenantId = tenant.TenantId;
        foreach (var old in await tariffs.ListAsync(t => t.TenantId == tenantId && cantons.Contains(t.Canton), cancellationToken).ConfigureAwait(false))
        {
            if (keys.Contains((old.Canton, old.ValidFrom)))
            {
                tariffs.Remove(old);
            }
        }

        foreach (var row in parsed)
        {
            var record = new PayrollWithholdingTaxTariffRecord
            {
                Canton = row.Canton,
                TariffCode = row.TariffCode,
                ValidFrom = DateOnly.FromDateTime(row.ValidFrom),
                IncomeFrom = row.IncomeFrom,
                IncomeStep = row.IncomeStep,
                MinimumTax = row.MinimumTax,
                RatePercent = row.RatePercent,
            };
            record.AssignTenant(tenantId);
            await tariffs.AddAsync(record, cancellationToken).ConfigureAwait(false);
        }

        return new PayrollTariffImportDto(parsed.Count);
    }
}
