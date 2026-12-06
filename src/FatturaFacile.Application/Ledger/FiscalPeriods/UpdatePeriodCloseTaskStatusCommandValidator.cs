// <copyright file="UpdatePeriodCloseTaskStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Validates <see cref="UpdatePeriodCloseTaskStatusCommand"/> (Laravel "UpdatePeriodCloseTaskStatusRequest"): the status is "open",
/// "done" or "waived"; the note has at most 1000 characters and is required when the task is waived.
/// </summary>
public sealed class UpdatePeriodCloseTaskStatusCommandValidator : AbstractValidator<UpdatePeriodCloseTaskStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePeriodCloseTaskStatusCommandValidator"/> class.
    /// </summary>
    public UpdatePeriodCloseTaskStatusCommandValidator()
    {
        _ = RuleFor(c => c.Status.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The status field is required.")
            .Must(PeriodCloseTaskStatuses.IsValid)
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = When(c => string.Equals(c.Status.Value, PeriodCloseTaskStatuses.Waived, StringComparison.Ordinal) && string.IsNullOrEmpty(c.Note.Value), () =>
            RuleFor(c => c.Note.Value)
                .Must(_ => false)
                .WithMessage("The note field is required when status is waived.")
                .OverridePropertyName("note"));
        _ = When(c => c.Note.Value is not null, () =>
            RuleFor(c => c.Note.Value)
                .MaximumLength(FiscalCalendarRules.TaskNoteMaxLength)
                .WithMessage($"The note field must not be greater than {FiscalCalendarRules.TaskNoteMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("note"));
    }
}
