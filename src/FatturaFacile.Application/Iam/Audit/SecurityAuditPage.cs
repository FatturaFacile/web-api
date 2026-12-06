// <copyright file="SecurityAuditPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// A page of the security audit trail.
/// </summary>
/// <param name="Items">The events of the page.</param>
/// <param name="Total">The number of events that match the filters.</param>
/// <param name="Page">The page number, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record SecurityAuditPage(IReadOnlyList<SecurityAuditEventDto> Items, int Total, int Page, int PerPage)
{
    /// <summary>
    /// Gets the number of the last page.
    /// </summary>
    public int LastPage => Math.Max(1, (int)Math.Ceiling(Total / (double)PerPage));
}
