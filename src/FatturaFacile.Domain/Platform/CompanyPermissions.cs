// <copyright file="CompanyPermissions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The permissions a user holds on a company.</summary>
public static class CompanyPermissions
{
    /// <summary>Views the company.</summary>
    public const string CompaniesView = "companies.view";

    /// <summary>Changes the company, its sites and its accounting settings.</summary>
    public const string CompaniesManage = "companies.manage";

    /// <summary>Manages the members of the company.</summary>
    public const string MembersManage = "companies.members.manage";

    /// <summary>Views the intercompany operations.</summary>
    public const string IntercompanyView = "companies.intercompany.view";

    /// <summary>Records and cancels the intercompany operations.</summary>
    public const string IntercompanyManage = "companies.intercompany.manage";

    /// <summary>Views the consolidation runs.</summary>
    public const string ConsolidationView = "companies.consolidation.view";

    /// <summary>Runs a consolidation.</summary>
    public const string ConsolidationRun = "companies.consolidation.run";

    /// <summary>The wildcard of the company permissions.</summary>
    public const string CompaniesWildcard = "companies.*";

    /// <summary>Gets every permission.</summary>
    public static IReadOnlyList<string> All { get; } =
        [CompaniesView, CompaniesManage, MembersManage, IntercompanyView, IntercompanyManage, ConsolidationView, ConsolidationRun];

    /// <summary>The permissions a role gives.</summary>
    /// <param name="role">The role key.</param>
    /// <returns>The permissions; none for an unknown role.</returns>
    public static IReadOnlyList<string> OfRole(string role) => role switch
    {
        CompanyRoles.CompanyAdmin => All,
        CompanyRoles.Accountant => [CompaniesView, IntercompanyView, IntercompanyManage, ConsolidationView],
        CompanyRoles.Viewer => [CompaniesView, IntercompanyView, ConsolidationView],
        _ => [],
    };
}
