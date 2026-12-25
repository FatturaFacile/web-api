// <copyright file="CompanyRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The roles of a company membership.</summary>
public static class CompanyRoles
{
    /// <summary>Every permission on the company.</summary>
    public const string CompanyAdmin = "company_admin";

    /// <summary>Views the company and records its intercompany operations.</summary>
    public const string Accountant = "accountant";

    /// <summary>Views only, the default.</summary>
    public const string Viewer = "viewer";

    /// <summary>Gets every role.</summary>
    public static IReadOnlyList<string> All { get; } = [CompanyAdmin, Accountant, Viewer];
}
