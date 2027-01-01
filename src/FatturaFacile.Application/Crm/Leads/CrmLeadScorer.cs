// <copyright file="CrmLeadScorer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>
/// Scores leads. The demographic and behavioral rules of the company win; without them the field and activity rules
/// apply; without any rule the built-in model does.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="events">The behaviour of the leads.</param>
/// <param name="activities">The activities.</param>
/// <param name="sources">The sources.</param>
/// <param name="settings">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmLeadScorer(
    IRepository<CrmLeadScoringRule> rules,
    IRepository<CrmLeadActivityEvent> events,
    IRepository<CrmActivity> activities,
    IRepository<CrmLeadSource> sources,
    CrmLeadSettingsStore settings,
    IDateTimeProvider clock)
{
    private static readonly JsonSerializerOptions Stored = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    private static readonly string[] Seniority = ["director", "vp", "c-level", "ceo", "cfo", "cto", "coo", "head", "chief", "president", "founder", "owner", "partner", "manager"];

    private static readonly Dictionary<string, int> Industries = new(StringComparer.OrdinalIgnoreCase)
    {
        ["manufacturing"] = 10,
        ["logistics"] = 10,
        ["retail"] = 8,
        ["construction"] = 8,
        ["professional_services"] = 6,
        ["it"] = 6,
        ["healthcare"] = 6,
    };

    private static readonly Dictionary<string, int> Regions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ticino"] = 5,
        ["lombardia"] = 5,
        ["piemonte"] = 4,
        ["veneto"] = 4,
        ["emilia-romagna"] = 4,
        ["lazio"] = 3,
    };

    /// <summary>Computes the score of a lead without changing it.</summary>
    /// <param name="lead">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score.</returns>
    public Task<CrmScoreResult> EvaluateAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        return EvaluateAsyncCoreAsync(lead, cancellationToken);
    }

    /// <summary>Scores a lead and stores the result on it.</summary>
    /// <param name="lead">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score.</returns>
    public async Task<CrmScoreResult> ApplyAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        var result = await EvaluateAsync(lead, cancellationToken).ConfigureAwait(false);
        lead.Score = result.Score;
        lead.Rating = result.Rating;
        lead.ScoreModel = result.Model;
        lead.ScoreBreakdown = Serialize(result.Breakdown);
        lead.ScoreCalculatedAt = clock.UtcNow;
        return result;
    }

    private static string? Serialize(IReadOnlyList<CrmScoreItem> items)
    {
        var json = JsonSerializer.Serialize(items, Stored);
        return json.Length > 8000 ? JsonSerializer.Serialize(items.Take(20), Stored) : json;
    }

    private static CrmScoreItem Item(string name, int points, string? reason, CrmLeadScoringRule? rule = null, int applications = 1) => new()
    {
        RuleId = rule?.Id,
        Code = rule?.Code ?? name.ToUpperInvariant().Replace(' ', '_'),
        Name = name,
        Rule = name,
        Points = points,
        Reason = reason,
        Applications = applications,
    };

    private static string? FieldValue(CrmLead lead, string? field, string? sourceCode) => field switch
    {
        "title" => lead.Title,
        "email" => lead.Email,
        "email_domain" => lead.Email?.Split('@') is { Length: 2 } parts ? parts[1] : null,
        "phone" => lead.Phone,
        "company_name" => lead.CompanyName,
        "website" => lead.Website,
        "country" => lead.Country,
        "status" => lead.Status,
        "industry" => lead.Industry,
        "state_region" => lead.Region,
        "product_line" => lead.ProductLine,
        "vat_number" => lead.VatNumber,
        "employee_count" => lead.CompanySize?.ToString(CultureInfo.InvariantCulture),
        "annual_revenue_estimate" => lead.EstimatedRevenue?.ToString(CultureInfo.InvariantCulture),
        "estimated_budget" => lead.EstimatedBudget?.ToString(CultureInfo.InvariantCulture),
        "lead_source_code" => sourceCode,
        "campaign_id" => lead.CampaignId?.ToString(),
        _ => null,
    };

    private static string? Detail(string? metadata, string path)
    {
        if (string.IsNullOrEmpty(metadata))
        {
            return null;
        }

        using var document = JsonDocument.Parse(metadata);
        var current = document.RootElement;
        foreach (var part in path.Split('.'))
        {
            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(part, out current))
            {
                return null;
            }
        }

        return current.ValueKind == JsonValueKind.String ? current.GetString() : current.GetRawText();
    }

    private static List<CrmScoreItem> FieldModel(CrmLead lead, IReadOnlyList<CrmLeadScoringRule> active, IReadOnlyList<CrmActivity> logged, string? sourceCode)
    {
        var items = new List<CrmScoreItem>();
        foreach (var rule in active)
        {
            if (string.Equals(rule.RuleType, "activity", StringComparison.Ordinal))
            {
                var matching = logged.Count(a => (rule.ActivityType is null || string.Equals(a.Type, rule.ActivityType, StringComparison.Ordinal)) && (rule.ActivityStatus is null || string.Equals(a.Status, rule.ActivityStatus, StringComparison.Ordinal)));
                if (matching == 0)
                {
                    continue;
                }

                var points = matching * rule.Points;
                if (rule.MaxPoints is { } cap)
                {
                    points = rule.Points >= 0 ? Math.Min(points, cap) : Math.Max(points, -Math.Abs(cap));
                }

                items.Add(Item(rule.Name, points, string.Create(CultureInfo.InvariantCulture, $"{matching} {rule.ActivityType}").Trim(), rule, matching));
            }
            else if (CrmRuleValue.Matches(FieldValue(lead, rule.Field, sourceCode), rule.Operator, rule.Value))
            {
                items.Add(Item(rule.Name, rule.Points, $"{rule.Field} {rule.Operator}", rule));
            }
        }

        return items;
    }

    private static List<CrmScoreItem> DefaultModel(CrmLead lead)
    {
        var items = new List<CrmScoreItem>();
        if (lead.Title is { } title && Seniority.Any(word => title.Contains(word, StringComparison.OrdinalIgnoreCase)))
        {
            items.Add(Item("Senior job title", 20, title));
        }

        if (!string.IsNullOrEmpty(lead.Email))
        {
            items.Add(CrmRuleValue.IsBusinessEmail(lead.Email) ? Item("Business email", 15, lead.Email) : Item("Personal email", 5, lead.Email));
        }

        if (!string.IsNullOrEmpty(lead.Phone))
        {
            items.Add(Item("Phone available", 10, lead.Phone));
        }

        if (!string.IsNullOrEmpty(lead.CompanyName))
        {
            items.Add(Item("Company known", 15, lead.CompanyName));
        }

        if (lead.EstimatedBudget is { } budget && budget > 0m)
        {
            items.Add(budget switch
            {
                >= 50_000m => Item("Budget from 50000", 30, reason: null),
                >= 10_000m => Item("Budget from 10000", 20, reason: null),
                _ => Item("Budget declared", 10, reason: null),
            });
        }

        if (!string.IsNullOrEmpty(lead.Website))
        {
            items.Add(Item("Website available", 10, lead.Website));
        }

        foreach (var (name, count, weight, cap) in new[] { ("Email opens", lead.EmailOpens, 2, 10), ("Catalog downloads", lead.CatalogDownloads, 8, 16), ("Site visits", lead.SiteVisits, 2, 10) })
        {
            if (count > 0)
            {
                items.Add(Item(name, Math.Min(count * weight, cap), count.ToString(CultureInfo.InvariantCulture), applications: count));
            }
        }

        if (lead.Industry is { } industry && Industries.TryGetValue(industry.Trim(), out var industryPoints))
        {
            items.Add(Item("Industry", industryPoints, industry));
        }

        if (lead.EstimatedRevenue is { } revenue && revenue >= 250_000m)
        {
            var revenuePoints = revenue switch
            {
                >= 10_000_000m => 15,
                >= 1_000_000m => 10,
                _ => 5,
            };
            items.Add(Item("Revenue", revenuePoints, reason: null));
        }

        if (lead.Region is { } region && Regions.TryGetValue(region.Trim(), out var regionPoints))
        {
            items.Add(Item("Region", regionPoints, region));
        }

        return items;
    }

    private List<CrmScoreItem> CategorizedModel(CrmLead lead, IReadOnlyList<CrmLeadScoringRule> active, IReadOnlyList<CrmLeadActivityEvent> behaviour)
    {
        var items = new List<CrmScoreItem>();
        foreach (var rule in active)
        {
            int applications;
            if (string.Equals(rule.Category, "behavioral", StringComparison.Ordinal))
            {
                var cutoff = rule.DecayDays is { } days ? clock.UtcNow.AddDays(-days) : (DateTime?)null;
                bool Applies(CrmLeadActivityEvent logged)
                {
                    var recent = cutoff is null || logged.OccurredAt >= cutoff;
                    var detailed = string.IsNullOrEmpty(rule.Field) || CrmRuleValue.Matches(Detail(logged.Metadata, rule.Field), rule.Operator, rule.Value);
                    return string.Equals(logged.Type, rule.EventType, StringComparison.Ordinal) && recent && detailed;
                }

                applications = behaviour.Count(Applies);
                applications = rule.MaxApplications is { } most ? Math.Min(applications, most) : applications;
            }
            else
            {
                applications = !string.IsNullOrEmpty(rule.Field) && CrmRuleValue.Matches(FieldValue(lead, rule.Field, sourceCode: null), rule.Operator, rule.Value) ? 1 : 0;
            }

            if (applications > 0)
            {
                items.Add(Item(rule.Name, applications * rule.Points, reason: null, rule, applications));
            }
        }

        return items;
    }

    private async Task<CrmScoreResult> EvaluateAsyncCoreAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        var active = (await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.Sequence).ThenBy(r => r.Category, StringComparer.Ordinal).ThenBy(r => r.Code, StringComparer.Ordinal)
            .ToList();
        var categorized = active.Where(r => r.Category is not null).ToList();
        List<CrmScoreItem> items;
        var model = "tenant_rules";
        if (categorized.Count > 0)
        {
            var behaviour = await events.ListAsync(e => e.LeadId == lead.Id, cancellationToken).ConfigureAwait(false);
            items = CategorizedModel(lead, categorized, behaviour);
        }
        else if (active.Count > 0)
        {
            var logged = await activities.ListAsync(a => a.RelatedType == CrmRelatedTypes.Lead && a.RelatedId == lead.Id, cancellationToken).ConfigureAwait(false);
            var sourceCode = lead.LeadSourceId is { } sourceId
                ? (await sources.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false))?.Code
                : null;
            items = FieldModel(lead, active, logged, sourceCode);
        }
        else
        {
            items = DefaultModel(lead);
            model = "default";
        }

        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var score = Math.Clamp(items.Sum(i => i.Points), 0, 100);
        return new CrmScoreResult { Score = score, Rating = CrmLeadSettingsStore.Rating(setting, score), Model = model, Breakdown = items };
    }
}
