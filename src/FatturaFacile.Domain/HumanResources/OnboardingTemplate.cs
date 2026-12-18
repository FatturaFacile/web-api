// <copyright file="OnboardingTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A template of onboarding tasks, each due some days after the start.</summary>
public sealed class OnboardingTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind (see <see cref="OnboardingKinds"/>).</summary>
    public string Kind { get; set; } = OnboardingKinds.Onboarding;

    /// <summary>Gets or sets the name, unique within the company.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the tasks, as a JSON array of title and days after the start.</summary>
    public string Tasks { get; set; } = "[]";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
