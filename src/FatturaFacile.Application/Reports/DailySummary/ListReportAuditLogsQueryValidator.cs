// <copyright file="ListReportAuditLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Validates <see cref="ListReportAuditLogsQuery"/>.
/// </summary>
public sealed class ListReportAuditLogsQueryValidator : AbstractValidator<ListReportAuditLogsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListReportAuditLogsQueryValidator"/> class.
    /// </summary>
    public ListReportAuditLogsQueryValidator()
    {
        _ = RuleFor(q => q.DeliveriesPage).GreaterThanOrEqualTo(1);
        _ = RuleFor(q => q.AuditPage).GreaterThanOrEqualTo(1);
    }
}
