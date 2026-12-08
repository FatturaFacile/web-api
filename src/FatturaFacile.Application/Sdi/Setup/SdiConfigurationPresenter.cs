// <copyright file="SdiConfigurationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// Builds the view of an SDI configuration.
/// </summary>
public static class SdiConfigurationPresenter
{
    /// <summary>
    /// Builds the view. The progressive is the higher of the configuration and of the tenant counter.
    /// </summary>
    /// <param name="configuration">The configuration.</param>
    /// <param name="tenant">The tenant, if found.</param>
    /// <returns>The view.</returns>
    public static SdiConfigurationDto Present(SdiConfiguration configuration, Tenant? tenant)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new SdiConfigurationDto(
            configuration.TransmitterCountryCode,
            configuration.TransmitterFiscalCode,
            Math.Max(configuration.ProgressivoInvioCounter, tenant?.SdiFileCounter ?? 0),
            configuration.ChannelType,
            configuration.DefaultCodiceDestinatario,
            configuration.PecAddress,
            configuration.CertificateReference,
            configuration.AutoSignOnSend,
            configuration.LegalArchivingEnabled,
            configuration.SandboxSimulatorEnabled,
            configuration.SignatureMode,
            configuration.EncryptedCredentials is not null,
            configuration.EncryptedCertificate is not null);
    }
}
