// <copyright file="ApprovalCardDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>An approval card sent into a chat (table "interactive_approval_card_deliveries").</summary>
public sealed class ApprovalCardDelivery : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest channel, message or external user identifier.</summary>
    public const int ExternalIdMaxLength = 160;

    /// <summary>The longest language tag.</summary>
    public const int LocaleMaxLength = 5;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the approval the card belongs to.</summary>
    public Guid ApprovalInstanceId { get; set; }

    /// <summary>Gets or sets the step the card decides.</summary>
    public Guid? ApprovalStepId { get; set; }

    /// <summary>Gets or sets the member who received it.</summary>
    public Guid RecipientUserId { get; set; }

    /// <summary>Gets or sets the platform (<see cref="WorkspacePlatforms"/>).</summary>
    public string PlatformType { get; set; } = string.Empty;

    /// <summary>Gets or sets the conversation that holds the card.</summary>
    public string? ExternalChannelId { get; set; }

    /// <summary>Gets or sets the message that holds the card.</summary>
    public string? ExternalMessageId { get; set; }

    /// <summary>Gets or sets the state (<see cref="ApprovalCardStates"/>).</summary>
    public string CardState { get; set; } = ApprovalCardStates.PendingAction;

    /// <summary>Gets or sets the language of the card.</summary>
    public string? Locale { get; set; }

    /// <summary>Gets or sets the comment given with the decision.</summary>
    public string? ActionComment { get; set; }

    /// <summary>Gets or sets the external account that decided.</summary>
    public string? ActionedByExternalUserId { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? ActionedAt { get; set; }

    /// <summary>Gets or sets until when it can be decided.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
