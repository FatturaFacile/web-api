// <copyright file="ListSecurityAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Lists the security audit trail of the active tenant, newest first.
/// </summary>
/// <param name="From">Only events at or after this instant (UTC).</param>
/// <param name="To">Only events at or before this instant (UTC).</param>
/// <param name="SubjectUserId">Only events about this user.</param>
/// <param name="EventType">Only events of this type.</param>
/// <param name="Status">Only events with this outcome ("success" or "failure").</param>
/// <param name="AuthMethod">Only events with this authentication method.</param>
/// <param name="Page">The page number, from 1.</param>
/// <param name="PerPage">The page size, 5 to 100.</param>
public sealed record ListSecurityAuditQuery(
    DateTime? From,
    DateTime? To,
    Guid? SubjectUserId,
    string? EventType,
    string? Status,
    string? AuthMethod,
    int Page = 1,
    int PerPage = 25) : IQuery<SecurityAuditPage>;
