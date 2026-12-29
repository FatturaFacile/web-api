// <copyright file="ChildcareMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A message between the kindergarten and the family of a child (table "cc_messages").</summary>
public sealed class ChildcareMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the direction (see <see cref="ChildcareMessageDirections"/>).</summary>
    public string Direction { get; set; } = ChildcareMessageDirections.ToFamily;

    /// <summary>Gets or sets the encrypted text.</summary>
    public string BodyProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the staff member who wrote it.</summary>
    public Guid? SenderUserId { get; set; }

    /// <summary>Gets or sets the family contact who wrote it.</summary>
    public Guid? SenderContactId { get; set; }

    /// <summary>Gets or sets when it was read.</summary>
    public DateTime? ReadAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
