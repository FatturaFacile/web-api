// <copyright file="AssociationMeetingAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A file attached to a meeting ("assoc_meeting_attachments").</summary>
public sealed class AssociationMeetingAttachment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the meeting.</summary>
    public Guid MeetingId { get; set; }

    /// <summary>Gets or sets the path in the private file store.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the original file name.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the content type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long Size { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
