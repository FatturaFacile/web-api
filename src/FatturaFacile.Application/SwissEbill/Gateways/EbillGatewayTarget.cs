// <copyright file="EbillGatewayTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// What a gateway needs to know about an issuer, with the secrets in clear. Never logged and never returned.
/// </summary>
/// <param name="SettingId">The issuer.</param>
/// <param name="Protocol">The protocol.</param>
/// <param name="ApiBaseUrl">The address of the gateway.</param>
/// <param name="ClientId">The client identifier.</param>
/// <param name="ClientSecret">The client secret in clear.</param>
/// <param name="PrivateKeyPem">The private key that signs payloads, in clear.</param>
public sealed record EbillGatewayTarget(Guid SettingId, string Protocol, string? ApiBaseUrl, string? ClientId, string ClientSecret, string PrivateKeyPem = "")
{
    /// <summary>
    /// Builds the target of an issuer.
    /// </summary>
    /// <param name="setting">The issuer.</param>
    /// <param name="secrets">The secret protector.</param>
    /// <returns>The target; a secret that cannot be decrypted is empty.</returns>
    public static EbillGatewayTarget From(EbillSetting setting, ISecretProtector secrets)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return new EbillGatewayTarget(setting.Id, setting.ChannelProtocol, setting.ApiBaseUrl, setting.ClientId, SdiSecrets.Reveal(secrets, setting.ClientSecret), SdiSecrets.Reveal(secrets, setting.PrivateKeyPem));
    }

    /// <summary>
    /// Describes the target without its secret.
    /// </summary>
    /// <returns>The issuer and the address.</returns>
    public override string ToString() => $"{SettingId} {ApiBaseUrl}";
}
