// <copyright file="WorkflowApprovalToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>
/// A single-use link that lets one approver decide one step without the application. Only the SHA-256 of the secret is
/// stored; the version makes a concurrent second use fail.
/// </summary>
public sealed class WorkflowApprovalToken : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the step.</summary>
    public Guid WorkflowInstanceStepId { get; set; }

    /// <summary>Gets or sets the SHA-256 of the secret, in lower case hex.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the only decision the link can take, "approve" or "reject".</summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>Gets or sets the approver the link was issued to.</summary>
    public Guid AuthorizedUserId { get; set; }

    /// <summary>Gets or sets the expiry.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Gets or sets when the link was used or locked.</summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the approver must sign in and prove the password or code again.</summary>
    public bool RequiresReauth { get; set; }

    /// <summary>Gets or sets the document amount at the time of issue.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets how the link was delivered.</summary>
    public string Channel { get; set; } = "push";

    /// <summary>Gets or sets the number of wrong passwords or codes.</summary>
    public int FailedReauthCount { get; set; }

    /// <summary>Gets or sets the concurrency token.</summary>
    public int LockVersion { get; set; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
