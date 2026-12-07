// <copyright file="CreateLedgerBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Validates <see cref="CreateLedgerBudgetCommand"/> (Laravel "StoreLedgerBudgetRequest"): the fiscal year exists and the name is
/// not used by another budget of that year.
/// </summary>
public sealed class CreateLedgerBudgetCommandValidator : AbstractValidator<CreateLedgerBudgetCommand>
{
    private readonly IRepository<FiscalYear> _years;
    private readonly IRepository<LedgerBudget> _budgets;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateLedgerBudgetCommandValidator"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    /// <param name="budgets">The budget repository.</param>
    public CreateLedgerBudgetCommandValidator(IRepository<FiscalYear> years, IRepository<LedgerBudget> budgets)
    {
        _years = years;
        _budgets = budgets;

        _ = RuleFor(c => c.FiscalYearId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal year id field is required.")
            .MustAsync(YearExistsAsync)
            .WithMessage("The selected fiscal year id is invalid.")
            .OverridePropertyName("fiscal_year_id");
        _ = RuleFor(c => c.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The name field is required.")
            .MaximumLength(LedgerBudget.NameMaxLength)
            .WithMessage("The name field must not be greater than 190 characters.")
            .MustAsync(NameIsFreeAsync)
            .WithMessage(BudgetErrors.NameTakenMessage)
            .OverridePropertyName("name");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(LedgerBudget.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 5000 characters.")
            .OverridePropertyName("notes");
    }

    private async Task<bool> YearExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _years.AnyAsync(y => y.Id == value, cancellationToken).ConfigureAwait(false);

    private async Task<bool> NameIsFreeAsync(CreateLedgerBudgetCommand command, string? name, CancellationToken cancellationToken)
    {
        return command.FiscalYearId is not { } yearId
            || !await _budgets.AnyAsync(b => b.FiscalYearId == yearId && b.Name == name, cancellationToken).ConfigureAwait(false);
    }
}
