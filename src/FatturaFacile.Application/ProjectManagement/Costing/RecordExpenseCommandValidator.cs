// <copyright file="RecordExpenseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="RecordExpenseCommand"/>.</summary>
public sealed class RecordExpenseCommandValidator : AbstractValidator<RecordExpenseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordExpenseCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public RecordExpenseCommandValidator(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) => CostingRules.Expense(failures, command, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)));
    }
}
