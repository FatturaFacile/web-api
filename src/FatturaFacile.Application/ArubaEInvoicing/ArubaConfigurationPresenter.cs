// <copyright file="ArubaConfigurationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Builds the view of the configuration. The password, the tokens and the stored webhook secret are never part of it.</summary>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The company of the request.</param>
/// <param name="vault">The vault of the secrets.</param>
public sealed class ArubaConfigurationPresenter(IRepository<Tenant> tenants, ITenantProvider tenantProvider, ArubaCredentialVault vault)
{
    /// <summary>Builds the view of a configuration.</summary>
    /// <param name="configuration">The configuration, or <see langword="null"/> when the company has none.</param>
    /// <param name="newWebhookSecret">The webhook secret that was just generated, to show once; otherwise <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<ArubaConfigurationDto> PresentAsync(ArubaConfiguration? configuration, string? newWebhookSecret, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var active = tenant is not null && string.Equals(tenant.SdiChannel, SdiChannels.Aruba, StringComparison.Ordinal);
        return configuration is null ? Defaults(active) : Describe(configuration, active, newWebhookSecret);
    }

    private static ArubaConfigurationDto Defaults(bool active)
    {
        var tier = ArubaTier.All[0];
        return new ArubaConfigurationDto
        {
            Environment = ArubaEnvironments.Demo,
            CodiceDestinatario = ArubaConfiguration.DefaultCodiceDestinatario,
            SenderCountryCode = "IT",
            AutoSign = true,
            Enabled = true,
            HourlyLimit = tier.HourlyLimit,
            AnnualLimit = tier.AnnualLimit,
            ChannelActive = active,
        };
    }

    private ArubaConfigurationDto Describe(ArubaConfiguration configuration, bool active, string? newWebhookSecret) =>
        new()
        {
            Configured = true,
            Environment = configuration.Environment,
            Username = vault.Reveal(configuration.Username),
            HasPassword = !string.IsNullOrEmpty(configuration.Password),
            CodiceDestinatario = configuration.CodiceDestinatario,
            SenderVatCode = configuration.SenderVatCode,
            SenderCountryCode = configuration.SenderCountryCode,
            AutoSign = configuration.AutoSign,
            Enabled = configuration.Enabled,
            Tier = configuration.Tier,
            HourlyLimit = configuration.HourlyLimit,
            HourlyUsed = configuration.HourlyUsed,
            AnnualLimit = configuration.AnnualLimit,
            UsedSpaceKb = configuration.UsedSpaceKb,
            MaxSpaceKb = configuration.MaxSpaceKb,
            UserInfo = configuration.UserInfo,
            LastSigninAt = configuration.LastSigninAt,
            LastConnectionTestAt = configuration.LastConnectionTestAt,
            LastSyncOutAt = configuration.LastSyncOutAt,
            LastSyncInAt = configuration.LastSyncInAt,
            LastMulticedentiSyncAt = configuration.LastMulticedentiSyncAt,
            LastUsageUpdateAt = configuration.LastUsageUpdateAt,
            LastError = configuration.LastError,
            ChannelActive = active,
            HasWebhookSecret = !string.IsNullOrEmpty(configuration.WebhookSecretHash),
            WebhookSecret = newWebhookSecret,
        };
}
