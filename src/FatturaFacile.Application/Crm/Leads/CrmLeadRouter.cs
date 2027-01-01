// <copyright file="CrmLeadRouter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Assigns leads with the routing rules.</summary>
/// <param name="rules">The rules.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmLeadRouter(
    IRepository<CrmLeadRoutingRule> rules,
    IRepository<TenantMembership> memberships,
    CrmReferences references,
    IDateTimeProvider clock)
{
    /// <summary>Tells whether a lead meets conditions.</summary>
    /// <param name="lead">The lead.</param>
    /// <param name="conditions">The conditions.</param>
    /// <returns>Whether it does.</returns>
    public static bool Matches(CrmLead lead, CrmRoutingConditions conditions)
    {
        ArgumentNullException.ThrowIfNull(lead);
        ArgumentNullException.ThrowIfNull(conditions);
        if (!Accepts(conditions.Countries, lead.Country) || !Accepts(conditions.Regions, lead.Region)
            || !Accepts(conditions.ProductLines, lead.ProductLine) || !Accepts(conditions.Ratings, lead.Rating))
        {
            return false;
        }

        return conditions is { EmployeeMin: null, EmployeeMax: null } || Sized(lead.CompanySize, conditions);
    }

    /// <summary>Assigns a lead; the caller saves it.</summary>
    /// <param name="lead">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<CrmRoutingResult> RouteAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        return RouteAsyncCoreAsync(lead, cancellationToken);
    }

    private static bool Sized(int? size, CrmRoutingConditions conditions) =>
        size is { } employees && !(employees < conditions.EmployeeMin) && !(employees > conditions.EmployeeMax);

    private static bool Accepts(IReadOnlyList<string>? allowed, string? value) =>
        allowed is not { Count: > 0 } || (value is not null && allowed.Any(item => string.Equals(item.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase)));

    private async Task<Guid?> PickAsync(CrmLeadRoutingRule rule, CancellationToken cancellationToken)
    {
        var assignees = CrmRoutingJson.Users(rule.AssigneeUserIds);
        if (assignees.Count == 0)
        {
            return null;
        }

        var tenantId = references.TenantId;
        var members = (await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false))
            .Select(m => m.UserId)
            .ToHashSet();
        var fixedChoice = string.Equals(rule.Strategy, "fixed", StringComparison.Ordinal);
        var start = fixedChoice ? 0 : rule.RoundRobinCursor;
        for (var offset = 0; offset < assignees.Count; offset++)
        {
            var index = (start + offset) % assignees.Count;
            if (members.Contains(assignees[index]))
            {
                if (!fixedChoice)
                {
                    rule.RoundRobinCursor = (index + 1) % assignees.Count;
                    rules.Update(rule);
                }

                return assignees[index];
            }
        }

        return null;
    }

    private async Task<CrmRoutingResult> RouteAsyncCoreAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        var active = (await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.Priority).ThenBy(r => r.CreatedAt)
            .ToList();
        var rule = active.Find(r => !r.IsDefault && Matches(lead, CrmRoutingJson.Read(r.Conditions))) ?? active.Find(r => r.IsDefault);
        var assignee = rule is null ? null : await PickAsync(rule, cancellationToken).ConfigureAwait(false);
        lead.AssignedUserId = assignee;
        lead.AssignedAt = assignee is null ? null : clock.UtcNow;
        return new CrmRoutingResult(assignee, rule?.Id, rule?.IsDefault ?? false);
    }
}
