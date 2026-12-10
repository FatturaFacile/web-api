// <copyright file="TenantReportSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.TenantSettings;

/// <summary>
/// The company level settings of the scheduled ERP reports as the API returns them; a company that never saved any gets the
/// defaults with a null identifier.
/// </summary>
public sealed record TenantReportSettingDto
{
    /// <summary>Gets the settings, or null for the unsaved defaults.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the IANA time zone.</summary>
    public string Timezone { get; init; } = string.Empty;

    /// <summary>Gets the default frequency.</summary>
    public string DefaultFrequency { get; init; } = string.Empty;

    /// <summary>Gets the default time of day.</summary>
    public string DefaultSendTime { get; init; } = string.Empty;

    /// <summary>Gets the sender name.</summary>
    public string? SenderName { get; init; }

    /// <summary>Gets the sender address.</summary>
    public string? SenderEmail { get; init; }

    /// <summary>Gets the logo address.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Gets the primary color.</summary>
    public string PrimaryColor { get; init; } = string.Empty;

    /// <summary>Gets the secondary color.</summary>
    public string SecondaryColor { get; init; } = string.Empty;

    /// <summary>Gets the HTML at the top of the report.</summary>
    public string? CustomHeaderHtml { get; init; }

    /// <summary>Gets the HTML at the bottom of the report.</summary>
    public string? CustomFooterHtml { get; init; }

    /// <summary>Gets the sections that are on.</summary>
    public IReadOnlyList<string> EnabledModules { get; init; } = [];

    /// <summary>Gets the reports the company may send per hour.</summary>
    public int RateLimitPerHour { get; init; }

    /// <summary>Gets when the settings were last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
