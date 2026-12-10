// <copyright file="AuditStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.AuditLedger;

/// <summary>
/// Where the export packages of the audit ledger are stored (section "AuditStorage").
/// </summary>
public sealed class AuditStorageOptions
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "AuditStorage";

    /// <summary>
    /// Gets or sets the directory of the packages; "App_Data/audit" next to the application when empty.
    /// </summary>
    public string? Directory { get; set; }
}
