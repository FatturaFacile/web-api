// <copyright file="LedgerSettingsComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Builds the ledger settings of the tenant (Laravel "LedgerSettingsService::show"). The Swiss imparity principle defaults to
/// enforced for a Swiss tenant and the unrealised gains to a provision there, to recognition elsewhere.
/// </summary>
/// <param name="settings">The ledger settings repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="resolver">The posting account resolver.</param>
public sealed class LedgerSettingsComposer(
    IRepository<LedgerSetting> settings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    PostingAccountResolver resolver)
{
    /// <summary>
    /// The country the Swiss imparity principle applies to.
    /// </summary>
    public const string SwissCountry = "CH";

    /// <summary>
    /// Builds the settings of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    /// <exception cref="EntityNotFoundException">The active tenant does not exist.</exception>
    public async Task<LedgerSettingsDto> ComposeAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var country = tenant.Country.ToUpperInvariant();
        var resolved = await resolver.ResolveAllAsync(tenant, cancellationToken).ConfigureAwait(false);

        var accounts = resolved.ToDictionary(
            pair => pair.Key,
            pair => new PostingAccountDto(pair.Value.Account?.Id, pair.Value.Account?.AccountCode, pair.Value.Account?.Name, pair.Value.Source),
            StringComparer.Ordinal);
        var enforceImparity = setting?.EnforceSwissImparityPrinciple ?? string.Equals(country, SwissCountry, StringComparison.Ordinal);
        var defaultTreatment = string.Equals(country, SwissCountry, StringComparison.Ordinal) && enforceImparity
            ? UnrealisedGainTreatments.Provision
            : UnrealisedGainTreatments.Recognise;
        var treatment = string.IsNullOrEmpty(setting?.UnrealisedGainTreatment) ? defaultTreatment : setting.UnrealisedGainTreatment;
        return new LedgerSettingsDto(
            accounts,
            setting?.ManualJournalApprovalRequired ?? false,
            setting?.ManualJournalApprovalThreshold?.ToString("F4", CultureInfo.InvariantCulture),
            setting?.FxUnrealisedGainProvisionAccountId ?? accounts[PostingAccountRoles.FxUnrealisedGainProvision].AccountId,
            enforceImparity,
            treatment);
    }
}
