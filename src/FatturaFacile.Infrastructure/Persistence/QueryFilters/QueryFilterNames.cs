// <copyright file="QueryFilterNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.QueryFilters;

/// <summary>
/// The names of the query filters of <see cref="ApplicationDbContext"/>, for "IgnoreQueryFilters([...])".
/// </summary>
public static class QueryFilterNames
{
    /// <summary>
    /// The tenant isolation filter (Laravel "TenantScope").
    /// </summary>
    public const string Tenant = "Tenant";

    /// <summary>
    /// The company isolation filter (Laravel "CompanyScope").
    /// </summary>
    public const string Company = "Company";

    /// <summary>
    /// The soft-delete filter (Laravel "SoftDeletingScope").
    /// </summary>
    public const string SoftDelete = "SoftDelete";
}
