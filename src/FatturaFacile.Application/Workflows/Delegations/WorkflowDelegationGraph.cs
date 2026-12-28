// <copyright file="WorkflowDelegationGraph.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Follows delegation chains: A delegates to B and B to C, so C stands in for A as well, up to three hops.</summary>
public static class WorkflowDelegationGraph
{
    /// <summary>The longest chain followed.</summary>
    public const int MaxDepth = 3;

    /// <summary>Tells whether a delegation covers an approval.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="subjectType">The subject type of the document.</param>
    /// <param name="amount">The amount of the document, when known.</param>
    /// <returns>The result.</returns>
    public static bool Covers(WorkflowDelegation delegation, string subjectType, decimal? amount)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        var types = JsonSerializer.Deserialize<List<string>>(delegation.DocumentTypesJson) ?? [];
        var listed = types.Count == 0 || types.Contains(subjectType, StringComparer.Ordinal);
        var withinCap = !(amount > delegation.AmountCap);
        var inScope = types.Count > 0
            || string.Equals(delegation.Scope, WorkflowDelegationScopes.Everything, StringComparison.Ordinal)
            || string.Equals(delegation.Scope, ScopeOf(subjectType), StringComparison.Ordinal);
        return listed && withinCap && inScope;
    }

    /// <summary>Tells whether a member stands in for another one for an approval.</summary>
    /// <param name="active">The delegations in force.</param>
    /// <param name="assignee">Who the step belongs to.</param>
    /// <param name="actor">Who wants to decide it.</param>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The result.</returns>
    public static bool StandsIn(IReadOnlyList<WorkflowDelegation> active, Guid assignee, Guid actor, string subjectType, decimal? amount)
    {
        ArgumentNullException.ThrowIfNull(active);
        if (assignee == actor)
        {
            return false;
        }

        if (active.Any(d => d.DelegatorUserId == assignee && d.DelegateUserId == actor && Covers(d, subjectType, amount)))
        {
            return true;
        }

        var current = assignee;
        HashSet<Guid> visited = [assignee];
        for (var depth = 0; depth < MaxDepth; depth++)
        {
            var next = active.Where(d => d.DelegatorUserId == current && Covers(d, subjectType, amount)).OrderBy(d => d.StartsAt).FirstOrDefault();
            if (next is null || !visited.Add(next.DelegateUserId))
            {
                break;
            }

            current = next.DelegateUserId;
        }

        return current == actor;
    }

    /// <summary>The members whose delegations lead to a member, whatever they cover.</summary>
    /// <param name="open">The delegations.</param>
    /// <param name="actor">The member.</param>
    /// <returns>The delegators.</returns>
    public static IReadOnlySet<Guid> DelegatorsOf(IReadOnlyList<WorkflowDelegation> open, Guid actor)
    {
        ArgumentNullException.ThrowIfNull(open);
        HashSet<Guid> found = [];
        HashSet<Guid> frontier = [actor];
        for (var depth = 0; depth < MaxDepth && frontier.Count > 0; depth++)
        {
            frontier = [.. open.Where(d => frontier.Contains(d.DelegateUserId) && d.DelegatorUserId != actor && !found.Contains(d.DelegatorUserId)).Select(d => d.DelegatorUserId)];
            found.UnionWith(frontier);
        }

        return found;
    }

    /// <summary>Tells whether a new delegation would close a loop.</summary>
    /// <param name="open">The delegations not over yet.</param>
    /// <param name="delegator">The delegator of the new delegation.</param>
    /// <param name="delegateUser">The delegate of the new delegation.</param>
    /// <returns>The result.</returns>
    public static bool ClosesLoop(IReadOnlyList<WorkflowDelegation> open, Guid delegator, Guid delegateUser)
    {
        ArgumentNullException.ThrowIfNull(open);
        HashSet<Guid> seen = [delegateUser];
        HashSet<Guid> frontier = [delegateUser];
        for (var depth = 0; depth <= MaxDepth && frontier.Count > 0; depth++)
        {
            List<Guid> targets = [.. open.Where(d => frontier.Contains(d.DelegatorUserId)).Select(d => d.DelegateUserId)];
            if (targets.Contains(delegator))
            {
                return true;
            }

            frontier = [.. targets.Where(seen.Add)];
        }

        return false;
    }

    private static string? ScopeOf(string subjectType) => subjectType switch
    {
        "purchase_order" or "purchase_requisition" or "passive_invoice" => WorkflowDelegationScopes.Procurement,
        "sales_quote" => WorkflowDelegationScopes.Invoicing,
        "leave_request" => WorkflowDelegationScopes.HumanResources,
        _ => null,
    };
}
