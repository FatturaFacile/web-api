// <copyright file="RecruitingEmailTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The e-mail a candidate receives when the application reaches a stage, in one locale; one per stage and locale.</summary>
public sealed class RecruitingEmailTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the stage (see <see cref="ApplicationStages"/>).</summary>
    public string Stage { get; set; } = ApplicationStages.Applied;

    /// <summary>Gets or sets the locale (see <see cref="RecruitingLocales"/>).</summary>
    public string Locale { get; set; } = RecruitingLocales.English;

    /// <summary>Gets or sets the subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the body.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the e-mail is sent.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
