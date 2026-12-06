// <copyright file="PrivacySensitiveAccessLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A read or export of sensitive personal data (table "privacy_sensitive_access_logs", Swiss DPOOP art. 4).
/// </summary>
/// <param name="subjectType">The kind of subject.</param>
/// <param name="subjectId">The subject (cut to 64 characters).</param>
/// <param name="dataCategory">The category of the data read.</param>
/// <param name="action">The action ("read", "portability_export").</param>
/// <param name="occurredAt">When it happened (UTC).</param>
public sealed class PrivacySensitiveAccessLog(string subjectType, string subjectId, string dataCategory, string action, DateTime occurredAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the subject identifier.
    /// </summary>
    public const int SubjectIdMaxLength = 64;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user that accessed the data.
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// Gets the kind of subject.
    /// </summary>
    public string SubjectType { get; } = subjectType;

    /// <summary>
    /// Gets the subject.
    /// </summary>
    public string SubjectId { get; } = subjectId.Length > SubjectIdMaxLength ? subjectId[..SubjectIdMaxLength] : subjectId;

    /// <summary>
    /// Gets the category of the data.
    /// </summary>
    public string DataCategory { get; } = dataCategory;

    /// <summary>
    /// Gets the action.
    /// </summary>
    public string Action { get; } = action;

    /// <summary>
    /// Gets the IP address of the caller.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets when the access happened.
    /// </summary>
    public DateTime OccurredAt { get; } = occurredAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets who accessed the data and from where.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="ipAddress">The IP address.</param>
    public void AttributeTo(Guid? userId, string? ipAddress)
    {
        UserId = userId;
        IpAddress = ipAddress;
    }
}
