// <copyright file="NotificationEmailRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Picks the template of an event and fills it in, wrapped in the branding of the company.</summary>
/// <param name="templates">The templates.</param>
/// <param name="brandings">The branding.</param>
public sealed partial class NotificationEmailRenderer(IRepository<NotificationEmailTemplate> templates, IRepository<NotificationBrandingSetting> brandings)
{
    [GeneratedRegex(@"\{\{\s*(?<key>[a-zA-Z0-9_.-]+)\s*\}\}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Placeholder { get; }

    [GeneratedRegex("<[^>]*>", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tags { get; }

    /// <summary>Fills a template; values are HTML encoded in the HTML part.</summary>
    /// <param name="template">The template; without one the message alone is used.</param>
    /// <param name="branding">The branding.</param>
    /// <param name="variables">The values of the placeholders.</param>
    /// <returns>The e-mail.</returns>
    public static NotificationEmail Render(NotificationEmailTemplate? template, NotificationBrandingSetting? branding, IReadOnlyDictionary<string, string> variables)
    {
        ArgumentNullException.ThrowIfNull(variables);
        var subject = Fill(template?.Subject ?? "{{ title }}", variables, encode: false);
        var html = Fill(template?.BodyHtml ?? "<p>{{ message }}</p>", variables, encode: true);
        var text = Fill(template is null ? "{{ message }}" : template.BodyText ?? Tags.Replace(template.BodyHtml, " "), variables, encode: false);
        return new NotificationEmail(subject.ReplaceLineEndings(" "), Wrap(html, branding), text, branding?.SenderName, branding?.SenderEmail);
    }

    /// <summary>Gets the active template: the company copy, else the default of the language, English or Italian.</summary>
    /// <param name="eventKey">The event.</param>
    /// <param name="locale">The language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template, if any.</returns>
    public async Task<NotificationEmailTemplate?> FindAsync(string eventKey, string locale, CancellationToken cancellationToken)
    {
        var rows = await templates.ListAsync(t => t.EventKey == eventKey && t.IsActive, cancellationToken).ConfigureAwait(false);
        return rows.FirstOrDefault(t => t.TenantId != null && string.Equals(t.Locale, locale, StringComparison.Ordinal))
            ?? new[] { locale, "en", "it-CH" }
                .Select(language => rows.FirstOrDefault(t => t.TenantId == null && string.Equals(t.Locale, language, StringComparison.Ordinal)))
                .FirstOrDefault(t => t is not null);
    }

    /// <summary>Gets the branding of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The branding, if the company set one.</returns>
    public async Task<NotificationBrandingSetting?> BrandingAsync(CancellationToken cancellationToken)
    {
        var rows = await brandings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    private static string Fill(string content, IReadOnlyDictionary<string, string> variables, bool encode) =>
        Placeholder.Replace(content, match =>
        {
            var value = variables.TryGetValue(match.Groups["key"].Value, out var found) ? found : string.Empty;
            return encode ? WebUtility.HtmlEncode(value) : value;
        });

    private static string Wrap(string body, NotificationBrandingSetting? branding)
    {
        var primary = WebUtility.HtmlEncode(branding?.PrimaryColor ?? NotificationBrandingSetting.DefaultPrimaryColor);
        var secondary = WebUtility.HtmlEncode(branding?.SecondaryColor ?? NotificationBrandingSetting.DefaultSecondaryColor);
        var logo = string.IsNullOrEmpty(branding?.LogoUrl)
            ? "<span style=\"color:#ffffff;font-weight:700;font-size:18px;\">FatturaFacile</span>"
            : "<img src=\"" + WebUtility.HtmlEncode(branding.LogoUrl) + "\" alt=\"Logo\" style=\"max-height:40px;display:block;\">";
        var footer = string.IsNullOrEmpty(branding?.FooterText) ? "FatturaFacile ERP" : WebUtility.HtmlEncode(branding.FooterText);
        return "<!DOCTYPE html><html><body style=\"margin:0;padding:24px 0;background-color:#f5f7fa;font-family:Arial,sans-serif;\">"
            + "<table width=\"600\" align=\"center\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#ffffff;border:1px solid #e8e8e8;\">"
            + "<tr><td style=\"background:" + secondary + ";padding:16px 24px;border-bottom:3px solid " + primary + ";\">" + logo + "</td></tr>"
            + "<tr><td style=\"padding:24px;color:#262626;font-size:14px;line-height:1.6;\">" + body + "</td></tr>"
            + "<tr><td style=\"background:#fafafa;padding:16px 24px;color:#8c8c8c;font-size:12px;\">" + footer + "</td></tr></table></body></html>";
    }
}
