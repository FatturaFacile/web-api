// <copyright file="AuditLedgerOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The settings of the audit ledger (section "AuditLedger"): the master keys of the hash chain and of the signed packages, one per
/// key version.
/// </summary>
public sealed class AuditLedgerOptions
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "AuditLedger";

    /// <summary>
    /// Gets the master keys by key version ("1": "base64:..."). A key may be prefixed with "base64:".
    /// </summary>
    public IDictionary<string, string> MasterKeys { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// Gets or sets the version of the key new entries are written with.
    /// </summary>
    public int ActiveKeyVersion { get; set; } = 1;

    /// <summary>
    /// Gets or sets a value indicating whether a fixed key may be used when no master key is configured. For development and tests
    /// only: in production a missing key is an error.
    /// </summary>
    public bool AllowDevelopmentFallbackKey { get; set; }
}
