// <copyright file="OpenBankingOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>The "OpenBanking" configuration section (Laravel "config/open_banking.php").</summary>
public sealed class OpenBankingOptions
{
    /// <summary>The name of the section.</summary>
    public const string SectionName = "OpenBanking";

    /// <summary>Gets or sets the driver: "refused" (default), "local" or "sandbox".</summary>
    public string Driver { get; set; } = "refused";
}
