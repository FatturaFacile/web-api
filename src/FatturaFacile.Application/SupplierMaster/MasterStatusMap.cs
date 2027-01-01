// <copyright file="MasterStatusMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Maps the qualification statuses of the master data form on the procurement statuses.</summary>
public static class MasterStatusMap
{
    private static readonly IReadOnlyDictionary<string, string[]> Map = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["draft"] = [SupplierQualificationStatuses.Prospect],
        ["pending_review"] = [SupplierQualificationStatuses.InQualification],
        ["qualified"] = [SupplierQualificationStatuses.Qualified, SupplierQualificationStatuses.Conditional, SupplierQualificationStatuses.Preferred],
        ["suspended"] = [SupplierQualificationStatuses.Suspended, SupplierQualificationStatuses.Expired],
        ["blacklisted"] = [SupplierQualificationStatuses.Blacklisted, SupplierQualificationStatuses.Disqualified],
    };

    /// <summary>Gets the form statuses.</summary>
    public static IReadOnlyCollection<string> MasterStatuses { get; } = [.. Map.Keys];

    /// <summary>Gets the procurement statuses a form status covers.</summary>
    /// <param name="master">The form status.</param>
    /// <returns>The procurement statuses.</returns>
    public static IReadOnlyList<string> Procurement(string master) => Map.TryGetValue(master, out var statuses) ? statuses : [master];

    /// <summary>Gets the form status of a procurement status.</summary>
    /// <param name="status">The procurement status.</param>
    /// <returns>The form status.</returns>
    public static string Master(string status) =>
        Map.FirstOrDefault(p => p.Value.Contains(status, StringComparer.Ordinal)).Key
        ?? (SupplierQualificationStatuses.IsValid(status) ? status : "draft");
}
