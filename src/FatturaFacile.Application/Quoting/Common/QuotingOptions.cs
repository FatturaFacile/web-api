// <copyright file="QuotingOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Common;

/// <summary>
/// The settings of the quoting module (Laravel "config/quoting.php"), section "Quoting".
/// </summary>
public sealed class QuotingOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "Quoting";

    /// <summary>Gets or sets the prefix of the quote numbers.</summary>
    public string NumberPrefix { get; set; } = "OFF";

    /// <summary>Gets or sets the days a quote stays valid when the sender does not choose.</summary>
    public int DefaultValidityDays { get; set; } = 30;

    /// <summary>Gets or sets the base address of the customer portal; the token of a proposal is appended to it.</summary>
    public string PortalUrl { get; set; } = "https://app.fatturafacile.test/proposals";

    /// <summary>Gets or sets the directory the signed proposals and the audit certificates are stored in.</summary>
    public string? StorageDirectory { get; set; }
}
