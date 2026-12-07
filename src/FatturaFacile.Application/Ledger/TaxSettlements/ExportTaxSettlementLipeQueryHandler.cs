// <copyright file="ExportTaxSettlementLipeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="ExportTaxSettlementLipeQuery"/>: needs accounting access (Laravel policy "export").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class ExportTaxSettlementLipeQueryHandler(
    LedgerAccountingAccess access,
    IRepository<VatSettlement> settlements,
    IRepository<VatTaxSetting> settings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider) : IRequestHandler<ExportTaxSettlementLipeQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportTaxSettlementLipeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportTaxSettlementLipeQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TaxSettlementErrors.Missing();
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return TaxSettlementLipeBuilder.Build(settlement, tenant ?? throw TaxSettlementErrors.Refuse("vat_number", "The company has no VAT number."), (setting ?? new VatTaxSetting()).ToValues());
    }
}
