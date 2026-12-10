// <copyright file="ExportAuditLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Validates <see cref="ExportAuditLogsQuery"/>: the filters of the register.
/// </summary>
public sealed class ExportAuditLogsQueryValidator : AuditLogFilterValidator<ExportAuditLogsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportAuditLogsQueryValidator"/> class.
    /// </summary>
    public ExportAuditLogsQueryValidator()
        : base(q => q.Filter)
    {
    }
}
