// <copyright file="CommunicationChannelSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>The configuration of a channel of the company (table "communication_channels").</summary>
public sealed class CommunicationChannelSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the driver.</summary>
    public string Driver { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether messages may leave on the channel.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Gets or sets the protected credentials (a JSON object before protection).</summary>
    public string? ProtectedCredentials { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
