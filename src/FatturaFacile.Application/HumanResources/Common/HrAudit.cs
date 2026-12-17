// <copyright file="HrAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Privacy.Compliance.Subjects;

namespace FatturaFacile.Application.HumanResources.Common;

/// <summary>Writes the audit ledger and the sensitive access log of the personnel records.</summary>
/// <param name="ledger">The audit ledger.</param>
/// <param name="accessLog">The sensitive access log.</param>
public sealed class HrAudit(IAuditLedger ledger, SensitiveAccessLogger accessLog)
{
    /// <summary>The data category of the personnel records.</summary>
    public const string Category = "hr_employee_records";

    private const string ModuleCode = "MODULE_18_HR";

    /// <summary>Appends a ledger entry; the details must not contain personal identifiers.</summary>
    /// <param name="action">The action name.</param>
    /// <param name="resourceType">The type of the record.</param>
    /// <param name="resourceId">The identifier of the record.</param>
    /// <param name="details">The state after the action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, string resourceType, Guid resourceId, IReadOnlyDictionary<string, object?> details, CancellationToken cancellationToken) =>
        ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, resourceType, resourceId.ToString("D"), After: details), cancellationToken);

    /// <summary>Records that personnel data was read.</summary>
    /// <param name="subjectId">The employee identifier, or "*" for a list.</param>
    /// <param name="action">The kind of access.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReadAsync(string subjectId, string action, CancellationToken cancellationToken) =>
        accessLog.RecordAsync("employee", subjectId, Category, action, ipAddress: null, cancellationToken);
}
