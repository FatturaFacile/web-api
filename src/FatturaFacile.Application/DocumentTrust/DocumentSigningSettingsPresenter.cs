// <copyright file="DocumentSigningSettingsPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Turns the signing settings row into its view.</summary>
public static class DocumentSigningSettingsPresenter
{
    /// <summary>Presents the signing settings of a company.</summary>
    /// <param name="setting">The row, or <see langword="null"/> when nothing was saved yet.</param>
    /// <param name="now">The current time, in UTC.</param>
    /// <returns>The view.</returns>
    public static DocumentSigningSettingsDto Present(DocumentSigningSetting? setting, DateTime now) => new()
    {
        Driver = setting?.Driver ?? SigningDrivers.Local,
        Drivers = SigningDrivers.All,
        HasCertificate = !string.IsNullOrEmpty(setting?.Certificate),
        HasPrivateKey = !string.IsNullOrEmpty(setting?.PrivateKey),
        HasPassphrase = !string.IsNullOrEmpty(setting?.Passphrase),
        CertificateExpiresAt = setting?.CertificateExpiresAt,
        CertificateExpired = setting?.CertificateExpiresAt is { } expiry && expiry <= now,
    };
}
