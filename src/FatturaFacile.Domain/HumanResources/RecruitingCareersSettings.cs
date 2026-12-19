// <copyright file="RecruitingCareersSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The careers page and the pipeline switches of a company (one row per company).</summary>
public sealed class RecruitingCareersSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The consent text version of a company that has not chosen.</summary>
    public const string DefaultConsentTextVersion = "v1";

    /// <summary>The months an application is kept when the company has not chosen.</summary>
    public const int DefaultRetentionMonths = 6;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the unique slug of the public careers page.</summary>
    public string? CareersSlug { get; set; }

    /// <summary>Gets or sets a value indicating whether the public careers page is on.</summary>
    public bool CareersEnabled { get; set; }

    /// <summary>Gets or sets the company name shown on the page; the name of the company when empty.</summary>
    public string? CompanyName { get; set; }

    /// <summary>Gets or sets the introduction by locale, as a JSON object.</summary>
    public string Intro { get; set; } = "{}";

    /// <summary>Gets or sets the privacy notice by locale, as a JSON object.</summary>
    public string PrivacyNotice { get; set; } = "{}";

    /// <summary>Gets or sets the link of the privacy policy.</summary>
    public string? PrivacyPolicyUrl { get; set; }

    /// <summary>Gets or sets the version of the consent text.</summary>
    public string ConsentTextVersion { get; set; } = DefaultConsentTextVersion;

    /// <summary>Gets or sets the months an application is kept by default.</summary>
    public int RetentionDefaultMonths { get; set; } = DefaultRetentionMonths;

    /// <summary>Gets or sets the switches by stage (enabled, auto_email), as a JSON object.</summary>
    public string Pipeline { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
