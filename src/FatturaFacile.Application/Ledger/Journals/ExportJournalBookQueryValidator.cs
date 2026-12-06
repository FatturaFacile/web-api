// <copyright file="ExportJournalBookQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Validates <see cref="ExportJournalBookQuery"/> with the rules of Laravel "JournalBookController@export": the fiscal year is required
/// and the end date is not before the start date. Unknown years answer 404 afterwards.
/// </summary>
public sealed class ExportJournalBookQueryValidator : AbstractValidator<ExportJournalBookQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportJournalBookQueryValidator"/> class.
    /// </summary>
    public ExportJournalBookQueryValidator()
    {
        _ = RuleFor(q => q.FiscalYearId)
            .NotNull()
            .WithMessage("The fiscal year id field is required.")
            .OverridePropertyName("fiscal_year_id");
        _ = When(q => q.From is not null && q.To is not null, () =>
            RuleFor(q => q.To!.Value)
                .Must((query, to) => to >= query.From!.Value)
                .WithMessage("The to field must be a date after or equal to from.")
                .OverridePropertyName("to"));
    }
}
