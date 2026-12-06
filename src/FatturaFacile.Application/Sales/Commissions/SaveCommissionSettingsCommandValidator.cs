// <copyright file="SaveCommissionSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="SaveCommissionSettingsCommand"/> with the rules of Laravel "SaveCommissionSettingsRequest": both
/// accounts are required and must exist in the chart of accounts of the tenant.
/// </summary>
public sealed class SaveCommissionSettingsCommandValidator : AbstractValidator<SaveCommissionSettingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveCommissionSettingsCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The chart of accounts lookup.</param>
    public SaveCommissionSettingsCommandValidator(IChartAccountLookup accounts)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        _ = RuleFor(c => c.ExpenseAccountId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The expense account id field is required.")
            .MustAsync(async (id, cancellationToken) => await accounts.ExistsAsync(id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected expense account id is invalid.")
            .OverridePropertyName("expense_account_id");

        _ = RuleFor(c => c.PayableAccountId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The payable account id field is required.")
            .MustAsync(async (id, cancellationToken) => await accounts.ExistsAsync(id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected payable account id is invalid.")
            .OverridePropertyName("payable_account_id");
    }
}
