// <copyright file="UpdateTenantReportSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.TenantSettings;

/// <summary>
/// Creates or replaces the scheduled ERP report settings of the active company (Laravel "UpdateTenantReportSettingRequest").
/// </summary>
public sealed record UpdateTenantReportSettingsCommand : ICommand<TenantReportSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the IANA time zone.</summary>
    public string? Timezone { get; init; }

    /// <summary>Gets the default frequency.</summary>
    public string? DefaultFrequency { get; init; }

    /// <summary>Gets the default time of day ("HH:mm").</summary>
    public string? DefaultSendTime { get; init; }

    /// <summary>Gets the sender name.</summary>
    public string? SenderName { get; init; }

    /// <summary>Gets the sender address.</summary>
    public string? SenderEmail { get; init; }

    /// <summary>Gets the logo address.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Gets the primary color ("#rrggbb").</summary>
    public string? PrimaryColor { get; init; }

    /// <summary>Gets the secondary color ("#rrggbb").</summary>
    public string? SecondaryColor { get; init; }

    /// <summary>Gets the HTML at the top of the report.</summary>
    public string? CustomHeaderHtml { get; init; }

    /// <summary>Gets the HTML at the bottom of the report.</summary>
    public string? CustomFooterHtml { get; init; }

    /// <summary>Gets the sections that are on (at least one).</summary>
    public IReadOnlyList<string>? EnabledModules { get; init; }

    /// <summary>Gets the reports the company may send per hour (1 to 100000).</summary>
    public int? RateLimitPerHour { get; init; }
}
