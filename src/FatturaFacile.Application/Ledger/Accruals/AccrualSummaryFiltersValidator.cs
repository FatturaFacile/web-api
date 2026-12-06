// <copyright file="AccrualSummaryFiltersValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The rules of the schedule filters (Laravel "AccrualSummaryRequest"), shared by the queries that carry them.
/// </summary>
/// <typeparam name="T">The query type.</typeparam>
public abstract class AccrualSummaryFiltersValidator<T> : AbstractValidator<T>
    where T : AccrualSummaryFilters
{
    private readonly IRepository<FiscalYear> _years;
    private readonly IRepository<LedgerAccount> _accounts;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccrualSummaryFiltersValidator{T}"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    /// <param name="accounts">The account repository.</param>
    protected AccrualSummaryFiltersValidator(IRepository<FiscalYear> years, IRepository<LedgerAccount> accounts)
    {
        _years = years;
        _accounts = accounts;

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
        _ = When(q => q.AccrualType is not null, () =>
            RuleFor(q => q.AccrualType)
                .Must(AccrualTypes.IsValid)
                .WithMessage("The selected accrual type is invalid.")
                .OverridePropertyName("accrual_type"));
        _ = When(q => q.AccountId is not null, () =>
            RuleFor(q => q.AccountId)
                .MustAsync(AccountExistsAsync)
                .WithMessage("The selected account id is invalid.")
                .OverridePropertyName("account_id"));
        _ = When(q => q.SourceType is not null, () =>
            RuleFor(q => q.SourceType)
                .Must(AccrualSourceTypes.IsValid)
                .WithMessage("The selected source type is invalid.")
                .OverridePropertyName("source_type"));
        _ = When(q => q.Status is not null, () =>
            RuleFor(q => q.Status)
                .Must(AccrualItemStatuses.IsSchedule)
                .WithMessage("The selected status is invalid.")
                .OverridePropertyName("status"));
        _ = When(q => q.CompetenceFrom is not null && q.CompetenceTo is not null, () =>
            RuleFor(q => q.CompetenceTo)
                .Must((query, to) => to >= query.CompetenceFrom)
                .WithMessage("The competence to field must be a date after or equal to competence from.")
                .OverridePropertyName("competence_to"));
        _ = When(q => q.Search is not null, () =>
            RuleFor(q => q.Search)
                .MaximumLength(AccrualSummaryFilters.SearchMaxLength)
                .WithMessage("The search field must not be greater than 120 characters.")
                .OverridePropertyName("search"));
    }

    private async Task<bool> YearExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _years.AnyAsync(y => y.Id == value, cancellationToken).ConfigureAwait(false);

    private async Task<bool> AccountExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _accounts.AnyAsync(a => a.Id == value, cancellationToken).ConfigureAwait(false);
}
