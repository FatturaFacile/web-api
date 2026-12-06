// <copyright file="CreateAccrualCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Validates <see cref="CreateAccrualCommand"/> (Laravel "StoreAccrualRequest").
/// </summary>
public sealed class CreateAccrualCommandValidator : AbstractValidator<CreateAccrualCommand>
{
    /// <summary>
    /// The largest total amount.
    /// </summary>
    public const decimal MaxAmount = 99_999_999_999m;

    private readonly IRepository<LedgerAccount> _accounts;
    private readonly IRepository<CostCenter> _costCenters;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAccrualCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    /// <param name="costCenters">The cost center repository.</param>
    public CreateAccrualCommandValidator(IRepository<LedgerAccount> accounts, IRepository<CostCenter> costCenters)
    {
        _accounts = accounts;
        _costCenters = costCenters;

        _ = RuleFor(c => c.AccrualType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The accrual type field is required.")
            .Must(AccrualTypes.IsValid)
            .WithMessage("The selected accrual type is invalid.")
            .OverridePropertyName("accrual_type");
        _ = RuleFor(c => c.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The description field is required.")
            .MaximumLength(Accrual.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 255 characters.")
            .OverridePropertyName("description");
        _ = RuleFor(c => c.TotalAmount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The total amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The total amount field must be greater than 0.")
            .LessThanOrEqualTo(MaxAmount)
            .WithMessage("The total amount field must not be greater than 99999999999.")
            .OverridePropertyName("total_amount");
        _ = RuleFor(c => c.CoverageStart)
            .NotNull()
            .WithMessage("The coverage start field is required.")
            .OverridePropertyName("coverage_start");
        _ = RuleFor(c => c.CoverageEnd)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The coverage end field is required.")
            .Must((command, end) => command.CoverageStart is null || end > command.CoverageStart)
            .WithMessage("The coverage end field must be a date after coverage start.")
            .OverridePropertyName("coverage_end");
        _ = RuleFor(c => c.CutoffDate)
            .NotNull()
            .WithMessage("The cutoff date field is required.")
            .OverridePropertyName("cutoff_date");
        AccountRule(c => c.IncomeStatementAccountId, "income_statement_account_id");
        AccountRule(c => c.BalanceSheetAccountId, "balance_sheet_account_id");
        _ = When(c => c.CostCenterId is not null, () =>
            RuleFor(c => c.CostCenterId)
                .MustAsync(CostCenterExistsAsync)
                .WithMessage("The selected cost center id is invalid.")
                .OverridePropertyName("cost_center_id"));
    }

    private void AccountRule(System.Linq.Expressions.Expression<Func<CreateAccrualCommand, Guid?>> accessor, string name) =>
        RuleFor(accessor)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage($"The {name.Replace('_', ' ')} field is required.")
            .MustAsync(AccountExistsAsync)
            .WithMessage($"The selected {name.Replace('_', ' ')} is invalid.")
            .OverridePropertyName(name);

    private async Task<bool> AccountExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _accounts.AnyAsync(a => a.Id == value, cancellationToken).ConfigureAwait(false);

    private async Task<bool> CostCenterExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _costCenters.AnyAsync(c => c.Id == value, cancellationToken).ConfigureAwait(false);
}
