// <copyright file="CampaignMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Communication;

namespace FatturaFacile.Application.Communication;

/// <summary>Writes the message of a campaign to one member; the preview, the test and the sending use the same text.</summary>
public static class CampaignMessage
{
    private const int MaxSubjectLength = 255;

    private static readonly string[] BuiltIns = ["email", "campaign_name", "date"];

    /// <summary>Writes a message.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="member">The member.</param>
    /// <param name="now">The time of sending.</param>
    /// <returns>The subject and the text.</returns>
    public static (string Subject, string Body) Render(CommunicationCampaign campaign, CampaignMember member, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        ArgumentNullException.ThrowIfNull(member);
        var values = Variables(campaign, member, now);
        var subject = CommunicationText.Fill(campaign.Subject ?? campaign.Name, values, singleLine: true);
        return (
            subject.Length > MaxSubjectLength ? subject[..MaxSubjectLength] : subject,
            CommunicationText.Fill(campaign.Body, values, singleLine: false));
    }

    /// <summary>Refuses a text of a list campaign that names an unknown field or holds braces that are not a field.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="columns">The fields of the list.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The text cannot be merged.</exception>
    public static void EnsurePlaceholders(CommunicationCampaign campaign, IReadOnlyList<CampaignListColumn> columns)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        ArgumentNullException.ThrowIfNull(columns);
        if (CommunicationText.HasStrayBraces(campaign.Subject) || CommunicationText.HasStrayBraces(campaign.Body))
        {
            throw CommunicationErrors.StrayBraces();
        }

        var known = columns.Select(c => c.Name).Concat(BuiltIns).ToHashSet(StringComparer.Ordinal);
        var missing = CommunicationText.Placeholders(campaign.Subject, campaign.Body).Where(name => !known.Contains(name)).ToList();
        if (missing.Count > 0)
        {
            throw CommunicationErrors.MissingVariables(missing);
        }
    }

    private static Dictionary<string, string> Variables(CommunicationCampaign campaign, CampaignMember member, DateTime now)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["email"] = member.Fields is null ? member.Contact?.Email ?? string.Empty : member.Address ?? string.Empty,
            ["campaign_name"] = campaign.Name,
            ["date"] = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        if (member.Fields is { } fields)
        {
            // The columns of the list win over the built-in values.
            foreach (var (name, value) in fields)
            {
                values[name] = value;
            }

            return values;
        }

        var contact = member.Contact;
        var company = contact?.CompanyName ?? string.Empty;
        var person = $"{contact?.FirstName} {contact?.LastName}".Trim();
        values["name"] = company.Length > 0 ? company : person;
        values["first_name"] = contact?.FirstName ?? string.Empty;
        values["last_name"] = contact?.LastName ?? string.Empty;
        values["company_name"] = company;
        values["phone"] = contact?.Phone ?? string.Empty;
        return values;
    }
}
