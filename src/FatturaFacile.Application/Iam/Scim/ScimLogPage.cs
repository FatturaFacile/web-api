// <copyright file="ScimLogPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A page of the SCIM provisioning log.
/// </summary>
/// <param name="Items">The entries, newest first.</param>
/// <param name="Total">The number of entries matching the filters.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ScimLogPage(IReadOnlyList<ScimProvisioningLogDto> Items, int Total, int Page, int PerPage)
{
    /// <summary>
    /// Gets the last page.
    /// </summary>
    public int LastPage => Math.Max(1, (int)Math.Ceiling(Total / (double)PerPage));
}
