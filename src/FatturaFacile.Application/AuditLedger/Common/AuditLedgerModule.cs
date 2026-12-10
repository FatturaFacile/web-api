// <copyright file="AuditLedgerModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The module keys and the routes of the audit ledger. The ledger is read through the "audit_trail" module (owners, administrators
/// and the members who hold "audit.view"); the exports need "audit_export" ("audit.export") and the on-demand verification
/// "audit_verify" ("audit.verify").
/// </summary>
public static class AuditLedgerModule
{
    /// <summary>
    /// The module key.
    /// </summary>
    public const string Code = "audit_trail";

    /// <summary>
    /// The module key of the export packages ("audit.export").
    /// </summary>
    public const string ExportCode = "audit_export";

    /// <summary>
    /// The module key of the on-demand verification of the chain ("audit.verify").
    /// </summary>
    public const string VerifyCode = "audit_verify";

    /// <summary>
    /// The route of the ledger settings.
    /// </summary>
    public const string SettingsRoute = "api/v{version:apiVersion}/settings/audit-logs";

    /// <summary>
    /// The route of the history of a record.
    /// </summary>
    public const string HistoryRoute = "api/v{version:apiVersion}/audit/history";

    /// <summary>
    /// The module of the audit entries written by the ledger itself.
    /// </summary>
    public const string LedgerModuleCode = "AUDIT";
}
