// <copyright file="PrivacySensitiveAccessLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.AccessLogs;

/// <summary>
/// A line of the sensitive data access log as exposed by the API.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="UserId">The user that accessed the data.</param>
/// <param name="SubjectType">The kind of subject.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="DataCategory">The category of the data.</param>
/// <param name="Action">The action.</param>
/// <param name="IpAddress">The IP address of the caller.</param>
/// <param name="OccurredAt">When the access happened.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PrivacySensitiveAccessLogDto(
    Guid Id,
    Guid? TenantId,
    Guid? UserId,
    string SubjectType,
    string SubjectId,
    string DataCategory,
    string Action,
    string? IpAddress,
    DateTime OccurredAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
