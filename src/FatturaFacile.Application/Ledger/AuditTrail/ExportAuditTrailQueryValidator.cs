// <copyright file="ExportAuditTrailQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// Validates <see cref="ExportAuditTrailQuery"/> (Laravel "AuditTrailExportRequest"): the range is required and the format is csv or json.
/// </summary>
public sealed class ExportAuditTrailQueryValidator : AbstractValidator<ExportAuditTrailQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportAuditTrailQueryValidator"/> class.
    /// </summary>
    public ExportAuditTrailQueryValidator()
    {
        _ = RuleFor(q => q.From).NotNull().WithMessage("The from field is required.").OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((query, to) => query.From is null || to >= query.From)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.Format)
            .Must(format => format is null || string.Equals(format, ExportAuditTrailQuery.Csv, StringComparison.Ordinal) || string.Equals(format, ExportAuditTrailQuery.Json, StringComparison.Ordinal))
            .WithMessage("The selected format is invalid.")
            .OverridePropertyName("format");
    }
}
