// <copyright file="OaiSettingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Builds the view of the settings.</summary>
/// <param name="options">The options.</param>
public sealed class OaiSettingPresenter(IOptions<OpenApiInvoiceOptions> options)
{
    /// <summary>Gets the webhook address of a company.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="requestBaseUrl">The address under which the API was reached.</param>
    /// <returns>The absolute address.</returns>
    public string WebhookAddress(OaiSetting setting, string requestBaseUrl)
    {
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentNullException.ThrowIfNull(requestBaseUrl);
        var root = string.IsNullOrWhiteSpace(options.Value.PublicBaseUrl) ? requestBaseUrl : options.Value.PublicBaseUrl;
        return root.TrimEnd('/') + OaiCallbackBindings.WebhookPathPrefix + setting.WebhookSlug;
    }

    /// <summary>Builds the view.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="requestBaseUrl">The address under which the API was reached.</param>
    /// <param name="plainSecret">The secret, right after a rotation.</param>
    /// <returns>The view.</returns>
    public OaiSettingDto Present(OaiSetting setting, string requestBaseUrl, string? plainSecret = null)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return new OaiSettingDto
        {
            Id = setting.Id,
            IsEnabled = setting.IsEnabled,
            Environment = setting.Environment,
            BaseUrl = options.Value.HostFor(setting.Environment),
            HasApiToken = !string.IsNullOrEmpty(setting.ApiToken),
            TimeoutSeconds = setting.TimeoutSeconds,
            AutoSyncInvoices = setting.AutoSyncInvoices,
            EnabledCountries = setting.EnabledCountries.Split(',', StringSplitOptions.RemoveEmptyEntries),
            WebhookUrl = WebhookAddress(setting, requestBaseUrl),
            WebhookSecret = plainSecret,
            ConnectionStatus = setting.ConnectionStatus,
            LastConnectionTestedAt = setting.LastConnectionTestedAt,
            LastConnectionLatencyMs = setting.LastConnectionLatencyMs,
            LastConnectionMessage = setting.LastConnectionMessage,
        };
    }
}
