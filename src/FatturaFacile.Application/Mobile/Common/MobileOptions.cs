// <copyright file="MobileOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The settings of the mobile app (Laravel "config/mobile.php"), bound to the "Mobile" configuration section.
/// </summary>
public sealed class MobileOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "Mobile";

    /// <summary>Gets or sets the oldest app version the API accepts; the bootstrap payload tells older clients to update.</summary>
    public string MinAppVersion { get; set; } = "1.0.0";

    /// <summary>Gets or sets how long an authorization code of the PKCE flow lives, in seconds.</summary>
    public int PkceCodeTtlSeconds { get; set; } = 120;

    /// <summary>Gets or sets the page size of the offline delta sync.</summary>
    public int SyncPageSize { get; set; } = 200;

    /// <summary>Gets or sets the folder the published documents are kept in; empty for the "App_Data/payslips" folder of the host.</summary>
    public string? PayslipDirectory { get; set; }
}
