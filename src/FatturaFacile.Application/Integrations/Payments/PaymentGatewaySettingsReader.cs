// <copyright file="PaymentGatewaySettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Reads the gateway settings of the active tenant and protects their credentials.</summary>
/// <param name="settings">The settings.</param>
/// <param name="protector">The secret protector.</param>
public sealed class PaymentGatewaySettingsReader(IRepository<PaymentGatewaySetting> settings, ISecretProtector protector)
{
    /// <summary>The stored settings.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The row, or null when the tenant never chose a provider.</returns>
    public async Task<PaymentGatewaySetting?> FindAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    /// <summary>Protects credentials for storage.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The protected text, or null when nothing is set.</returns>
    public string? Protect(PaymentGatewayCredentials? credentials) =>
        credentials?.IsEmpty != false ? null : protector.Protect(JsonSerializer.Serialize(credentials));

    /// <summary>Recovers the credentials of the settings.</summary>
    /// <param name="setting">The settings.</param>
    /// <returns>The credentials, empty when none are stored.</returns>
    public PaymentGatewayCredentials Credentials(PaymentGatewaySetting? setting) =>
        setting?.ProtectedCredentials is { } stored
            ? JsonSerializer.Deserialize<PaymentGatewayCredentials>(protector.Unprotect(stored))!
            : new PaymentGatewayCredentials(SecretKey: null, WebhookSecret: null);
}
