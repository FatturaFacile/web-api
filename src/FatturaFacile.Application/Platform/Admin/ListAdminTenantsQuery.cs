// <copyright file="ListAdminTenantsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Lists the companies of the platform, optionally filtered by name.
/// </summary>
/// <param name="Search">The optional search text (at most 100 characters).</param>
/// <param name="Page">The one-based page, 1 by default.</param>
/// <param name="PerPage">The page size (1 to 100), 50 by default.</param>
public sealed record ListAdminTenantsQuery(string? Search, int? Page, int? PerPage) : IQuery<GridPagedResult<AdminTenantDto>>
{
    /// <summary>
    /// The default page size.
    /// </summary>
    public const int DefaultPerPage = 50;
}
