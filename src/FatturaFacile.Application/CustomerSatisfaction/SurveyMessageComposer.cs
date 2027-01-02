// <copyright file="SurveyMessageComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.CustomerSatisfaction;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Builds the invitation from the localized texts of the rule: on email one link per score, so a single click records the
/// answer; on SMS and WhatsApp the landing page. Every message ends with the opt-out link.
/// </summary>
/// <param name="options">The survey settings.</param>
/// <param name="frontend">The address of the frontend.</param>
public sealed class SurveyMessageComposer(IOptions<CustomerSatisfactionOptions> options, IOptions<ReportLinkOptions> frontend)
{
    /// <summary>The invitation of a dispatch.</summary>
    /// <param name="dispatch">The dispatch.</param>
    /// <param name="template">Its rule.</param>
    /// <param name="customerName">The name of the customer.</param>
    /// <returns>The message.</returns>
    public SurveyInvitation Compose(SurveyDispatch dispatch, SurveyTemplate template, string customerName)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        ArgumentNullException.ThrowIfNull(template);
        var texts = SurveyLocales.Pick(template.Messages, dispatch.Locale);
        var subject = Fill(texts?.Subject ?? template.Name, customerName);
        var body = new StringBuilder(Fill(texts?.Body ?? string.Empty, customerName)).Append("\n\n");
        var publicLink = options.Value.ApiUrl.TrimEnd('/') + "/api/v1/public/surveys/" + dispatch.DispatchToken;
        if (string.Equals(dispatch.Channel, SurveyVocabulary.Email, StringComparison.Ordinal))
        {
            if (!string.IsNullOrEmpty(texts?.OneClickLabel))
            {
                _ = body.Append(texts.OneClickLabel).Append('\n');
            }

            var scale = SurveyScale.For(template.SurveyType);
            for (var score = scale.Min; score <= scale.Max; score++)
            {
                _ = body.Append(CultureInfo.InvariantCulture, $"{score} -> {publicLink}/rate/{score}\n");
            }
        }
        else
        {
            var landing = options.Value.LandingUrl ?? (frontend.Value.FrontendUrl.TrimEnd('/') + "/survey");
            _ = body.Append(landing.TrimEnd('/')).Append('/').Append(dispatch.DispatchToken).Append('\n');
        }

        _ = body.Append('\n').Append(publicLink).Append("/opt-out");
        return new SurveyInvitation(subject, body.ToString());
    }

    private static string Fill(string text, string name) => text.Replace("{customer_name}", name, StringComparison.Ordinal);
}
