// <copyright file="SdiChannelPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Builds the view of the SDI channel of a tenant.
/// </summary>
public static class SdiChannelPresenter
{
    /// <summary>The settings key of the VAT nature of zero rated lines.</summary>
    public const string ZeroRateNatureSetting = "sdi_zero_rate_nature";

    /// <summary>
    /// Reads the stored provider credentials.
    /// </summary>
    /// <param name="secrets">The protector.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The credentials by name, empty when none is stored or readable.</returns>
    public static IDictionary<string, string> Credentials(ISecretProtector secrets, Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var json = SdiSecrets.Reveal(secrets, tenant.SdiApiCredentials);
        var stored = json.Length == 0 ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        return stored ?? [with(StringComparer.Ordinal)];
    }

    /// <summary>
    /// Builds the view.
    /// </summary>
    /// <param name="secrets">The protector, only used to name the stored credentials.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The view.</returns>
    public static SdiChannelDto Present(ISecretProtector secrets, Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var nature = tenant.Settings is not null && tenant.Settings.TryGetValue(ZeroRateNatureSetting, out var stored) && stored.ValueKind == JsonValueKind.String
            ? stored.GetString()
            : null;
        var webhook = SdiChannels.IsApiProvider(tenant.SdiChannel)
            ? $"/api/v1/webhooks/sdi/gateways/{tenant.Id}"
            : null;
        return new SdiChannelDto(
            tenant.SdiChannel,
            tenant.SdiEnvironment,
            tenant.PecEmail,
            tenant.SdiPecSmtpHost,
            tenant.SdiPecSmtpPort,
            tenant.SdiPecImapHost,
            tenant.SdiPecImapPort,
            tenant.SdiPecUsername,
            !string.IsNullOrEmpty(tenant.SdiPecPassword),
            tenant.SdiPecAddress,
            tenant.SdiPecFirstSentAt,
            [.. Credentials(secrets, tenant).Where(pair => !string.IsNullOrEmpty(pair.Value)).Select(pair => pair.Key)],
            tenant.SdiSignOutgoing,
            nature,
            tenant.AdeTelematicAddressRegistered,
            tenant.AdeConservationAgreementAt,
            tenant.SdiLastPollAt,
            webhook);
    }
}
