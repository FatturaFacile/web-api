// <copyright file="SurveyOptOut.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// A customer who does not want surveys, on every channel when the channel is null.
/// </summary>
public sealed class SurveyOptOut : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the refused channel; null refuses every one.</summary>
    public string? Channel { get; set; }

    /// <summary>Gets or sets the reason given.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
