// <copyright file="PaymentGatewaySetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Integrations;

/// <summary>The online payment provider of a tenant (Laravel "PaymentGatewaySetting"). The credentials are stored protected.</summary>
public sealed class PaymentGatewaySetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the provider name.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected credentials, never returned to a client.</summary>
    public string? ProtectedCredentials { get; set; }

    /// <summary>Gets or sets the payment methods offered to payers; null offers all the provider supports.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by the JSON string list converter.")]
    public List<string>? AllowedPaymentMethods { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
