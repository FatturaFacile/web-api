// <copyright file="PreviewAccrualQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Validates <see cref="PreviewAccrualQuery"/> (Laravel "PreviewAccrualRequest").
/// </summary>
public sealed class PreviewAccrualQueryValidator : AbstractValidator<PreviewAccrualQuery>
{
    private static readonly string[] Directions = ["cost", "revenue"];

    private readonly IRepository<FiscalYear> _years;

    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewAccrualQueryValidator"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    public PreviewAccrualQueryValidator(IRepository<FiscalYear> years)
    {
        _years = years;

        _ = RuleFor(q => q.TotalAmount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The total amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The total amount field must be greater than 0.")
            .LessThanOrEqualTo(CreateAccrualCommandValidator.MaxAmount)
            .WithMessage("The total amount field must not be greater than 99999999999.")
            .OverridePropertyName("total_amount");
        _ = RuleFor(q => q.CompetenceStartDate)
            .NotNull()
            .WithMessage("The competence start date field is required.")
            .OverridePropertyName("competence_start_date");
        _ = RuleFor(q => q.CompetenceEndDate)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The competence end date field is required.")
            .Must((query, end) => query.CompetenceStartDate is null || end >= query.CompetenceStartDate)
            .WithMessage("The competence end date field must be a date after or equal to competence start date.")
            .OverridePropertyName("competence_end_date");
        _ = When(q => q.Direction is not null, () =>
            RuleFor(q => q.Direction)
                .Must(direction => Directions.Contains(direction, StringComparer.Ordinal))
                .WithMessage("The selected direction is invalid.")
                .OverridePropertyName("direction"));
        _ = When(q => q.AccrualType is not null, () =>
            RuleFor(q => q.AccrualType)
                .Must(AccrualTypes.IsValid)
                .WithMessage("The selected accrual type is invalid.")
                .OverridePropertyName("accrual_type"));
        _ = When(q => q.FiscalYearId is not null, () =>
            RuleFor(q => q.FiscalYearId)
                .MustAsync(YearExistsAsync)
                .WithMessage("The selected fiscal year id is invalid.")
                .OverridePropertyName("fiscal_year_id"));
        _ = When(q => q.Year is not null, () =>
            RuleFor(q => q.Year)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(1900)
                .WithMessage("The year field must be at least 1900.")
                .LessThanOrEqualTo(2100)
                .WithMessage("The year field must not be greater than 2100.")
                .OverridePropertyName("year"));
    }

    private async Task<bool> YearExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _years.AnyAsync(y => y.Id == value, cancellationToken).ConfigureAwait(false);
}
