// <copyright file="LedgerRangeReportValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The rules of the range reports (Laravel "LedgerRangeReportRequest"): the range and the optional comparison range, the dimensions
/// that must exist, the book, the layout and the presentation currency.
/// </summary>
/// <typeparam name="T">The report query.</typeparam>
public abstract class LedgerRangeReportValidator<T> : AbstractValidator<T>
    where T : ILedgerRangeReport
{
    private readonly IRepository<CostCenter> _costCenters;
    private readonly IRepository<ProfitCenter> _profitCenters;

    /// <summary>
    /// Initializes a new instance of the <see cref="LedgerRangeReportValidator{T}"/> class.
    /// </summary>
    /// <param name="costCenters">The cost center repository.</param>
    /// <param name="profitCenters">The profit center repository.</param>
    protected LedgerRangeReportValidator(IRepository<CostCenter> costCenters, IRepository<ProfitCenter> profitCenters)
    {
        _costCenters = costCenters;
        _profitCenters = profitCenters;

        _ = RuleFor(q => q.From).NotNull().WithMessage("The from field is required.").OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((query, to) => query.From is null || to >= query.From)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.CompareFrom)
            .NotNull()
            .When(q => q.CompareTo is not null)
            .WithMessage("The compare from field is required when compare to is present.")
            .OverridePropertyName("compare_from");
        _ = RuleFor(q => q.CompareTo)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .When(q => q.CompareFrom is not null)
            .WithMessage("The compare to field is required when compare from is present.")
            .Must((query, to) => to is null || query.CompareFrom is null || to >= query.CompareFrom)
            .WithMessage("The compare to field must be a date after or equal to compare from.")
            .OverridePropertyName("compare_to");
        _ = When(q => q.CostCenterId is not null, () =>
            RuleFor(q => q.CostCenterId)
                .MustAsync(CostCenterExistsAsync)
                .WithMessage("The selected cost center id is invalid.")
                .OverridePropertyName("cost_center_id"));
        _ = When(q => q.ProfitCenterId is not null, () =>
            RuleFor(q => q.ProfitCenterId)
                .MustAsync(ProfitCenterExistsAsync)
                .WithMessage("The selected profit center id is invalid.")
                .OverridePropertyName("profit_center_id"));
        _ = RuleFor(q => q.Ledger)
            .Must(ledger => ledger is null || ClosingLedgerBooks.Accepted.Contains(ledger, StringComparer.Ordinal))
            .WithMessage("The selected ledger is invalid.")
            .OverridePropertyName("ledger");
        _ = RuleFor(q => q.Columns)
            .Must(columns => columns is null or 2 or 4)
            .WithMessage("The selected columns is invalid.")
            .OverridePropertyName("columns");
        _ = RuleFor(q => q.PresentationCurrency)
            .Must(currency => currency is null || currency.Length == PresentationScale.CurrencyLength)
            .WithMessage("The presentation currency field must be 3 characters.")
            .OverridePropertyName("presentation_currency");
    }

    private async Task<bool> CostCenterExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _costCenters.AnyAsync(c => c.Id == value, cancellationToken).ConfigureAwait(false);

    private async Task<bool> ProfitCenterExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _profitCenters.AnyAsync(c => c.Id == value, cancellationToken).ConfigureAwait(false);
}
