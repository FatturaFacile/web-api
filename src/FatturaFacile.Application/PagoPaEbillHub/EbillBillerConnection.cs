// <copyright file="EbillBillerConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Turns a biller profile into what the eBill gateways and the payload builder of Swiss eBill work with.</summary>
public static class EbillBillerConnection
{
    /// <summary>Builds the gateway target of a biller profile; the secrets are revealed.</summary>
    /// <param name="profile">The biller profile.</param>
    /// <param name="secrets">The secret protector.</param>
    /// <returns>The target.</returns>
    public static EbillGatewayTarget Target(EbillBillerProfile profile, ISecretProtector secrets)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new EbillGatewayTarget(
            profile.Id,
            EbillProtocols.RestJsonXml,
            profile.ApiBaseUrl,
            profile.ClientId,
            SdiSecrets.Reveal(secrets, profile.ClientSecret),
            SdiSecrets.Reveal(secrets, profile.PrivateKeyPem));
    }

    /// <summary>Builds the transient issuer the payload builder of Swiss eBill needs; it is never stored.</summary>
    /// <param name="profile">The biller profile.</param>
    /// <returns>The issuer.</returns>
    public static EbillSetting Issuer(EbillBillerProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var issuer = new EbillSetting(profile.WebhookSlug);
        issuer.SetIssuer(profile.BillerName, BillerIdValidator.Normalize(profile.BillerId));
        issuer.SetChannel(profile.Provider, EbillProtocols.RestJsonXml, profile.ApiBaseUrl, profile.ClientId);
        issuer.SetDelivery(enabled: true, autoSend: false, profile.AttachCourtesyPdf, EbillDocumentVersions.SixEbillXml);
        return issuer;
    }
}
