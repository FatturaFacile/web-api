// <copyright file="TenantReportSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The company level settings of the scheduled ERP reports (table "tenant_report_settings"): time zone, schedule defaults,
/// sender, branding, the sections that are on and the hourly limit.
/// </summary>
public sealed class TenantReportSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default primary color.</summary>
    public const string DefaultPrimaryColor = "#1890ff";

    /// <summary>The default secondary color.</summary>
    public const string DefaultSecondaryColor = "#001529";

    /// <summary>The default hourly limit.</summary>
    public const int DefaultRateLimitPerHour = 1000;

    private readonly List<string> _enabledModules = [];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the IANA time zone.</summary>
    public string Timezone { get; private set; } = "Europe/Zurich";

    /// <summary>Gets the default frequency.</summary>
    public string DefaultFrequency { get; private set; } = ReportFrequencies.Daily;

    /// <summary>Gets the default time of day.</summary>
    public string DefaultSendTime { get; private set; } = "07:00";

    /// <summary>Gets the sender name.</summary>
    public string? SenderName { get; private set; }

    /// <summary>Gets the sender address.</summary>
    public string? SenderEmail { get; private set; }

    /// <summary>Gets the logo address.</summary>
    public string? LogoUrl { get; private set; }

    /// <summary>Gets the primary color.</summary>
    public string PrimaryColor { get; private set; } = DefaultPrimaryColor;

    /// <summary>Gets the secondary color.</summary>
    public string SecondaryColor { get; private set; } = DefaultSecondaryColor;

    /// <summary>Gets the HTML at the top of the report.</summary>
    public string? CustomHeaderHtml { get; private set; }

    /// <summary>Gets the HTML at the bottom of the report.</summary>
    public string? CustomFooterHtml { get; private set; }

    /// <summary>Gets the sections that were switched on; empty means every section.</summary>
    public IReadOnlyList<string> EnabledModules => _enabledModules.AsReadOnly();

    /// <summary>Gets the reports the company may send per hour.</summary>
    public int RateLimitPerHour { get; private set; } = DefaultRateLimitPerHour;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets the sections that are on: every known section when none was chosen, else the chosen ones in report order.</summary>
    /// <returns>The section keys.</returns>
    public IReadOnlyList<string> EffectiveEnabledModules() =>
        _enabledModules.Count == 0 ? ReportModules.All : [.. ReportModules.All.Where(m => _enabledModules.Contains(m, StringComparer.Ordinal))];

    /// <summary>Gets a value indicating whether a section is on.</summary>
    /// <param name="module">The section key.</param>
    /// <returns><see langword="true"/> when the section is on.</returns>
    public bool IsModuleEnabled(string module) => EffectiveEnabledModules().Contains(module, StringComparer.Ordinal);

    /// <summary>Replaces every setting.</summary>
    /// <param name="values">The new values.</param>
    public void Apply(TenantReportSettingValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Timezone = CatalogText.Required(values.Timezone, 64, nameof(values));
        DefaultFrequency = CatalogText.Required(values.DefaultFrequency, 20, nameof(values));
        DefaultSendTime = CatalogText.Required(values.DefaultSendTime, 5, nameof(values));
        SenderName = CatalogText.Optional(values.SenderName, 160, nameof(values));
        SenderEmail = CatalogText.Optional(values.SenderEmail, 190, nameof(values));
        LogoUrl = CatalogText.Optional(values.LogoUrl, 500, nameof(values));
        PrimaryColor = CatalogText.Required(values.PrimaryColor, 7, nameof(values));
        SecondaryColor = CatalogText.Required(values.SecondaryColor, 7, nameof(values));
        CustomHeaderHtml = CatalogText.Optional(values.CustomHeaderHtml, 5000, nameof(values));
        CustomFooterHtml = CatalogText.Optional(values.CustomFooterHtml, 5000, nameof(values));
        RateLimitPerHour = values.RateLimitPerHour;
        _enabledModules.Clear();
        _enabledModules.AddRange(values.EnabledModules.Distinct(StringComparer.Ordinal));
    }
}
