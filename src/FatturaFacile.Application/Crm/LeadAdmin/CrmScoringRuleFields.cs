// <copyright file="CrmScoringRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>What the scoring rules accept.</summary>
public static class CrmScoringRuleFields
{
    /// <summary>The fields of demographic rules.</summary>
    public static readonly IReadOnlyList<string> Demographic =
    [
        "industry", "annual_revenue_estimate", "employee_count", "state_region", "country", "product_line", "title",
        "estimated_budget", "company_name", "email", "email_domain", "phone", "website", "vat_number",
    ];

    /// <summary>The fields of the engagement field rules.</summary>
    public static readonly IReadOnlyList<string> Engagement =
        ["title", "email", "phone", "company_name", "website", "country", "estimated_budget", "status", "lead_source_code", "campaign_id"];

    /// <summary>The comparisons of demographic and behavioral rules.</summary>
    public static readonly IReadOnlyList<string> Operators = ["eq", "in", "gte", "lte", "between", "contains", "exists"];

    /// <summary>The comparisons of the engagement field rules.</summary>
    public static readonly IReadOnlyList<string> EngagementOperators =
        ["filled", "empty", "equals", "not_equals", "contains", "in", "gte", "lte", "business_email"];

    /// <summary>Tells what is wrong in a categorized rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The field in error and the reason, or null.</returns>
    public static (string Field, string Message)? Check(CrmLeadScoringRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        var behavioral = string.Equals(rule.Category, "behavioral", StringComparison.Ordinal);
        if (behavioral && (rule.EventType is null || !CrmLeadEventTypes.All.Contains(rule.EventType, StringComparer.Ordinal)))
        {
            return ("event_type", "A behavioral rule needs an event.");
        }

        if (!behavioral && (rule.Field is null || !Demographic.Contains(rule.Field, StringComparer.Ordinal)))
        {
            return ("field", "A demographic rule needs a field of the lead.");
        }

        if (behavioral && string.IsNullOrEmpty(rule.Field))
        {
            return null;
        }

        if (rule.Operator is null || !Operators.Contains(rule.Operator, StringComparer.Ordinal))
        {
            return ("operator", "The operator is not valid.");
        }

        if (string.Equals(rule.Operator, "exists", StringComparison.Ordinal))
        {
            return null;
        }

        if (string.IsNullOrEmpty(rule.Value))
        {
            return ("value", "The value is required.");
        }

        using var document = JsonDocument.Parse(rule.Value);
        var value = document.RootElement;
        return rule.Operator switch
        {
            "in" or "between" when value.ValueKind != JsonValueKind.Array => ("value", "The value must be a list."),
            "gte" or "lte" when value.ValueKind != JsonValueKind.Number => ("value", "The value must be a number."),
            _ => null,
        };
    }
}
