// <copyright file="RequisitionApprovalChain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The approval chain of a requisition: the default delegation tiers of Laravel ("DelegationThresholdDomainService": department
/// manager from 0, division director from 1000, CFO from 10000.01) and the tenant roles allowed to decide each tier. The
/// defaults apply when the tenant has no active approval matrix for requisitions (see <see cref="RequisitionApprovalPlanner"/>).
/// </summary>
public static class RequisitionApprovalChain
{
    private static readonly IReadOnlyList<ApprovalTier> DefaultTiers =
    [
        new(1, "role", "department_manager", "Department Manager", 0m),
        new(2, "role", "division_director", "Division Director", 1000m),
        new(3, "role", "cfo", "CFO / CEO", 10000.01m),
    ];

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Resolves the tiers a requisition of the amount must pass (all the tiers whose threshold is reached, at least the first).
    /// </summary>
    /// <param name="amount">The estimated total.</param>
    /// <returns>The tiers, lowest level first.</returns>
    public static IReadOnlyList<ApprovalTier> Resolve(decimal amount)
    {
        var matched = DefaultTiers.Where(t => amount >= t.ThresholdMin).ToList();
        return matched.Count > 0 ? matched : [DefaultTiers[0]];
    }

    /// <summary>
    /// Serializes a chain.
    /// </summary>
    /// <param name="tiers">The tiers.</param>
    /// <returns>The JSON.</returns>
    public static string Serialize(IReadOnlyList<ApprovalTier> tiers) => JsonSerializer.Serialize(tiers, Json);

    /// <summary>
    /// Reads a stored chain.
    /// </summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The tiers, lowest level first.</returns>
    public static IReadOnlyList<ApprovalTier> Read(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : [.. (JsonSerializer.Deserialize<List<ApprovalTier>>(json, Json) ?? []).OrderBy(t => t.Level)];

    /// <summary>
    /// Determines whether a member may decide a tier: a "user" tier names one member, a "role" tier is decided by the role
    /// (see <see cref="Allows"/>).
    /// </summary>
    /// <param name="actorId">The deciding member.</param>
    /// <param name="memberRole">The role of the deciding member.</param>
    /// <param name="tier">The tier.</param>
    /// <returns><see langword="true"/> when the member may decide.</returns>
    public static bool AllowsActor(Guid? actorId, string? memberRole, ApprovalTier tier)
    {
        ArgumentNullException.ThrowIfNull(tier);
        return string.Equals(tier.ApproverType, ApproverTypes.User, StringComparison.Ordinal)
            ? actorId is { } id && Guid.TryParse(tier.ApproverValue, out var approver) && approver == id
            : Allows(memberRole, tier);
    }

    /// <summary>
    /// Determines whether a tenant role may decide a tier (Laravel: the exact role, the CFO tier also for the CEO and the
    /// owner, the admin tier also for the owner; here the owner and admin also stand for the manager tiers because the tenant
    /// has no department manager role).
    /// </summary>
    /// <param name="memberRole">The role of the deciding member.</param>
    /// <param name="tier">The tier.</param>
    /// <returns><see langword="true"/> when the member may decide.</returns>
    public static bool Allows(string? memberRole, ApprovalTier tier)
    {
        ArgumentNullException.ThrowIfNull(tier);
        var equal = string.Equals(memberRole, tier.ApproverValue, StringComparison.OrdinalIgnoreCase);
        var escalated = tier.ApproverValue switch
        {
            "cfo" => StatusMatch.In(memberRole, "ceo", TenantRoles.Owner),
            "division_director" => StatusMatch.In(memberRole, TenantRoles.Owner, TenantRoles.Admin),
            "department_manager" => StatusMatch.In(memberRole, TenantRoles.Owner, TenantRoles.Admin, "purchasing", "procurement_manager"),
            _ => StatusMatch.Is(memberRole, TenantRoles.Owner),
        };
        return equal || escalated;
    }
}
