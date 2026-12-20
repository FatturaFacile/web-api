// <copyright file="PagoPaConfigConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Turns a PagoPA configuration into what the gateways work with.</summary>
public static class PagoPaConfigConnection
{
    /// <summary>Builds the gateway target of a configuration; the secrets are revealed.</summary>
    /// <param name="config">The configuration.</param>
    /// <param name="secrets">The secret protector.</param>
    /// <returns>The target.</returns>
    public static PagoPaGatewayTarget Target(PagoPaIntermediaryConfig config, ISecretProtector secrets)
    {
        ArgumentNullException.ThrowIfNull(config);
        return new PagoPaGatewayTarget(
            config.Id,
            config.GpdBaseUrl,
            SdiSecrets.Reveal(secrets, config.ApiKey),
            SdiSecrets.Reveal(secrets, config.AppIoApiKey));
    }
}
