// <copyright file="ListAuditLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Validates <see cref="ListAuditLogsQuery"/>.
/// </summary>
public sealed class ListAuditLogsQueryValidator : AuditLogFilterValidator<ListAuditLogsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListAuditLogsQueryValidator"/> class.
    /// </summary>
    public ListAuditLogsQueryValidator()
        : base(q => q.Filter)
    {
    }
}
