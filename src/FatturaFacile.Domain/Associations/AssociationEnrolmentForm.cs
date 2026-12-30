// <copyright file="AssociationEnrolmentForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A public enrolment form, found by its random token ("assoc_enrolment_forms").
/// </summary>
public sealed class AssociationEnrolmentForm : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Approval without a board decision.</summary>
    public const string AutomaticApproval = "automatic";

    /// <summary>Approval by the board.</summary>
    public const string BoardApproval = "board";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the random token of the public link.</summary>
    public string PublicToken { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the associative year.</summary>
    public Guid YearId { get; set; }

    /// <summary>Gets or sets the membership type.</summary>
    public Guid MembershipTypeId { get; set; }

    /// <summary>Gets or sets the extra field definitions as JSON.</summary>
    public string? FieldsJson { get; set; }

    /// <summary>Gets or sets the approval mode.</summary>
    public string ApprovalMode { get; set; } = AutomaticApproval;

    /// <summary>Gets or sets a value indicating whether the form is published.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the opening time.</summary>
    public DateTime? OpensAt { get; set; }

    /// <summary>Gets or sets the closing time.</summary>
    public DateTime? ClosesAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
