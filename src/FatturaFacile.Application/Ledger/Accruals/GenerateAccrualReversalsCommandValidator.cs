// <copyright file="GenerateAccrualReversalsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Validates <see cref="GenerateAccrualReversalsCommand"/> (Laravel "GenerateAccrualReversalsRequest").
/// </summary>
public sealed class GenerateAccrualReversalsCommandValidator : AbstractValidator<GenerateAccrualReversalsCommand>
{
    private readonly IRepository<FiscalYear> _years;
    private readonly IRepository<Accrual> _accruals;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateAccrualReversalsCommandValidator"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    /// <param name="accruals">The accrual repository.</param>
    public GenerateAccrualReversalsCommandValidator(IRepository<FiscalYear> years, IRepository<Accrual> accruals)
    {
        _years = years;
        _accruals = accruals;

        _ = When(c => c.FiscalYearId is not null, () =>
            RuleFor(c => c.FiscalYearId)
                .MustAsync(YearExistsAsync)
                .WithMessage("The selected fiscal year id is invalid.")
                .OverridePropertyName("fiscal_year_id"));
        _ = When(c => c.Year is not null, () =>
            RuleFor(c => c.Year)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(1900)
                .WithMessage("The year field must be at least 1900.")
                .LessThanOrEqualTo(2100)
                .WithMessage("The year field must not be greater than 2100.")
                .OverridePropertyName("year"));
        _ = When(c => c.AccrualIds is not null, () =>
            RuleFor(c => c.AccrualIds).CustomAsync(ValidateAccrualIdsAsync));
    }

    private async Task ValidateAccrualIdsAsync(IReadOnlyList<Guid>? ids, ValidationContext<GenerateAccrualReversalsCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < ids!.Count; index++)
        {
            var id = ids[index];
            if (!await _accruals.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                var key = "accrual_ids." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, "The selected " + key + " is invalid.");
            }
        }
    }

    private async Task<bool> YearExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _years.AnyAsync(y => y.Id == value, cancellationToken).ConfigureAwait(false);
}
