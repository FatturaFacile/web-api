// <copyright file="EbillWebhookAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Settings;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// Completes an issuer view with the absolute address of its webhook.
/// </summary>
public static class EbillWebhookAddress
{
    /// <summary>
    /// Adds the address under which the request reached the API.
    /// </summary>
    /// <param name="setting">The issuer view.</param>
    /// <param name="request">The request.</param>
    /// <returns>The view with its webhook address.</returns>
    public static EbillSettingDto WithWebhookUrl(this EbillSettingDto setting, HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentNullException.ThrowIfNull(request);
        return setting with { WebhookUrl = $"{request.Scheme}://{request.Host}{request.PathBase}{setting.WebhookPath}" };
    }
}
