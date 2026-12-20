// <copyright file="PortalActivityLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// Audit trail of customer actions inside the customer portal (table "portal_activity_logs").
/// </summary>
public sealed class PortalActivityLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the action name.</summary>
    public const int ActionMaxLength = 100;

    /// <summary>The maximum length of the subject type.</summary>
    public const int SubjectTypeMaxLength = 100;

    /// <summary>The maximum length of the IP address.</summary>
    public const int IpAddressMaxLength = 45;

    /// <summary>The maximum length of the user agent.</summary>
    public const int UserAgentMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalActivityLog"/> class.
    /// </summary>
    /// <param name="contactId">The customer contact identifier.</param>
    /// <param name="portalAccessTokenId">The portal access token identifier.</param>
    /// <param name="action">The action name.</param>
    /// <param name="ipAddress">The client IP address.</param>
    public PortalActivityLog(Guid contactId, Guid portalAccessTokenId, string action, string ipAddress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress);
        ContactId = contactId;
        PortalAccessTokenId = portalAccessTokenId;
        Action = action.Length > ActionMaxLength ? action[..ActionMaxLength] : action;
        IpAddress = ipAddress.Length > IpAddressMaxLength ? ipAddress[..IpAddressMaxLength] : ipAddress;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalActivityLog"/> class for the persistence layer.</summary>
    private PortalActivityLog()
    {
        Action = string.Empty;
        IpAddress = "127.0.0.1";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the customer contact identifier.</summary>
    public Guid ContactId { get; }

    /// <summary>Gets the portal access token identifier.</summary>
    public Guid PortalAccessTokenId { get; }

    /// <summary>Gets the action name.</summary>
    public string Action { get; }

    /// <summary>Gets the subject type, if any.</summary>
    public string? SubjectType { get; private set; }

    /// <summary>Gets the subject identifier, if any.</summary>
    public Guid? SubjectId { get; private set; }

    /// <summary>Gets the client IP address.</summary>
    public string IpAddress { get; }

    /// <summary>Gets the client user agent, if any.</summary>
    public string? UserAgent { get; private set; }

    /// <summary>Gets the serialized JSON metadata, if any.</summary>
    public string? MetadataJson { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the subject and optional metadata for the activity log entry.</summary>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="subjectId">The subject identifier.</param>
    /// <param name="userAgent">The client user agent.</param>
    /// <param name="metadataJson">The serialized JSON metadata.</param>
    public void WithDetails(string? subjectType, Guid? subjectId, string? userAgent, string? metadataJson)
    {
        SubjectType = subjectType?.Length > SubjectTypeMaxLength ? subjectType[..SubjectTypeMaxLength] : subjectType;
        SubjectId = subjectId;
        UserAgent = userAgent?.Length > UserAgentMaxLength ? userAgent[..UserAgentMaxLength] : userAgent;
        MetadataJson = metadataJson;
    }
}
