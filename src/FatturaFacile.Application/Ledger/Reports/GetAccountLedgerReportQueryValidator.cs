// <copyright file="GetAccountLedgerReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Validates <see cref="GetAccountLedgerReportQuery"/> (Laravel "AccountLedgerReportRequest"): the account and the range are required,
/// the page and its size are in bounds, the dimensions exist and the book is accepted.
/// </summary>
public sealed class GetAccountLedgerReportQueryValidator : AbstractValidator<GetAccountLedgerReportQuery>
{
    private readonly IRepository<CostCenter> _costCenters;
    private readonly IRepository<ProfitCenter> _profitCenters;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAccountLedgerReportQueryValidator"/> class.
    /// </summary>
    /// <param name="costCenters">The cost center repository.</param>
    /// <param name="profitCenters">The profit center repository.</param>
    public GetAccountLedgerReportQueryValidator(IRepository<CostCenter> costCenters, IRepository<ProfitCenter> profitCenters)
    {
        _costCenters = costCenters;
        _profitCenters = profitCenters;

        _ = RuleFor(q => q.AccountId).NotNull().WithMessage("The account id field is required.").OverridePropertyName("account_id");
        _ = RuleFor(q => q.From).NotNull().WithMessage("The from field is required.").OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((query, to) => query.From is null || to >= query.From)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.Page)
            .Must(page => page is null or >= 1)
            .WithMessage("The page field must be at least 1.")
            .OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage)
            .Cascade(CascadeMode.Stop)
            .Must(perPage => perPage is null or >= 1)
            .WithMessage("The per page field must be at least 1.")
            .Must(perPage => perPage is null or <= GetAccountLedgerReportQuery.MaxPerPage)
            .WithMessage("The per page field must not be greater than 500.")
            .OverridePropertyName("per_page");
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
    }

    private async Task<bool> CostCenterExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _costCenters.AnyAsync(c => c.Id == value, cancellationToken).ConfigureAwait(false);

    private async Task<bool> ProfitCenterExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _profitCenters.AnyAsync(c => c.Id == value, cancellationToken).ConfigureAwait(false);
}
