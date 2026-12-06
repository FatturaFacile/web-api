// <copyright file="GetMfaReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Gets a page of the second factor compliance report of the active tenant.
/// </summary>
/// <param name="Status">Filter: "enrolled" or "not_enrolled".</param>
/// <param name="Role">Filter by role.</param>
/// <param name="Search">Filter by name or e-mail address.</param>
/// <param name="Page">The page number, from 1.</param>
/// <param name="PerPage">The page size, 5 to 100.</param>
public sealed record GetMfaReportQuery(string? Status, string? Role, string? Search, int Page = 1, int PerPage = 25) : IQuery<MfaReportResult>;
