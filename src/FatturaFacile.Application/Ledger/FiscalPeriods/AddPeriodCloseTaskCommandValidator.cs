// <copyright file="AddPeriodCloseTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Validates <see cref="AddPeriodCloseTaskCommand"/> (Laravel "StorePeriodCloseTaskRequest"): the title is required and has at most 190
/// characters, the description at most 1000.
/// </summary>
public sealed class AddPeriodCloseTaskCommandValidator : AbstractValidator<AddPeriodCloseTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddPeriodCloseTaskCommandValidator"/> class.
    /// </summary>
    public AddPeriodCloseTaskCommandValidator()
    {
        _ = RuleFor(c => c.Title.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The title field is required.")
            .MaximumLength(FiscalCalendarRules.TaskTitleMaxLength)
            .WithMessage($"The title field must not be greater than {FiscalCalendarRules.TaskTitleMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName("title");
        _ = When(c => c.Description.Value is not null, () =>
            RuleFor(c => c.Description.Value)
                .MaximumLength(FiscalCalendarRules.TaskDescriptionMaxLength)
                .WithMessage($"The description field must not be greater than {FiscalCalendarRules.TaskDescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("description"));
    }
}
