// <copyright file="GetVatTaxSettingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// Handles <see cref="GetVatTaxSettingQuery"/> (Laravel "VatTaxSettingController@show"): needs an accounting role in the tenant.
/// </summary>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="access">The accounting access check.</param>
public sealed class GetVatTaxSettingQueryHandler(IRepository<VatTaxSetting> settings, LedgerAccountingAccess access)
    : IRequestHandler<GetVatTaxSettingQuery, VatTaxSettingDto>
{
    /// <inheritdoc/>
    public Task<VatTaxSettingDto> Handle(GetVatTaxSettingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<VatTaxSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return VatTaxSettingPresenter.ToDto(setting);
    }
}
