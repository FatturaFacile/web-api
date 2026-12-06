// <copyright file="MfaReportResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// A page of the second factor compliance report with the coverage of the whole tenant.
/// </summary>
/// <param name="Items">The rows of the page.</param>
/// <param name="Total">The number of rows that match the filters.</param>
/// <param name="Page">The page number, from 1.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Members">The number of active members of the tenant.</param>
/// <param name="Enrolled">The number of active members with a second factor.</param>
public sealed record MfaReportResult(IReadOnlyList<MfaReportRowDto> Items, int Total, int Page, int PerPage, int Members, int Enrolled)
{
    /// <summary>
    /// Gets the share of active members with a second factor, in percent.
    /// </summary>
    public int CoveragePercent => Members == 0 ? 100 : (int)Math.Round(100d * Enrolled / Members, MidpointRounding.AwayFromZero);
}
