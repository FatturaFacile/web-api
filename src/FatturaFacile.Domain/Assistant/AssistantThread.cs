// <copyright file="AssistantThread.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Assistant;

/// <summary>
/// A conversation of one user with the assistant ("assistant_threads").
/// </summary>
public sealed class AssistantThread : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the thread title.
    /// </summary>
    public const int TitleMaxLength = 120;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets or sets the owner user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the conversation title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the timestamp of the latest question in the thread.
    /// </summary>
    public DateTime? LastMessageAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
