// <copyright file="EbillSettingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Builds the public view of an issuer: secrets are write only, the caller only learns whether one is stored.
/// </summary>
public static class EbillSettingPresenter
{
    /// <summary>
    /// The path the webhook of an issuer is served under.
    /// </summary>
    public const string WebhookPrefix = "/api/v1/webhooks/swiss-ebill/";

    /// <summary>
    /// Presents an issuer.
    /// </summary>
    /// <param name="setting">The issuer.</param>
    /// <returns>The view.</returns>
    public static EbillSettingDto Present(EbillSetting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return new EbillSettingDto(
            setting.Id,
            setting.IssuerName,
            setting.IsDefault,
            setting.EbillEnabled,
            setting.BillerId,
            setting.Provider,
            setting.ChannelProtocol,
            setting.ApiBaseUrl,
            setting.ClientId,
            !string.IsNullOrEmpty(setting.ClientSecret),
            !string.IsNullOrEmpty(setting.SigningCertificatePem),
            !string.IsNullOrEmpty(setting.PrivateKeyPem),
            !string.IsNullOrEmpty(setting.WebhookSecret),
            setting.WebhookAuthMode,
            setting.WebhookMtlsFingerprint,
            setting.AutoSendOnInvoiceIssue,
            setting.AttachCourtesyPdf,
            setting.DefaultEbinterfaceVersion,
            setting.LastConnectionTestedAt,
            setting.ConnectionStatus,
            setting.LastConnectionLatencyMs,
            setting.LastConnectionMessage,
            WebhookPrefix + setting.WebhookSlug);
    }
}
