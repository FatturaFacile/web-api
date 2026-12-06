// <copyright file="UpdatePayrollLedgerSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Validates <see cref="UpdatePayrollLedgerSettingsCommand"/> with the rules of Laravel "UpdatePayrollLedgerSettingRequest": every
/// account sent must be an account of the tenant.
/// </summary>
public sealed class UpdatePayrollLedgerSettingsCommandValidator : AbstractValidator<UpdatePayrollLedgerSettingsCommand>
{
    private readonly IRepository<LedgerAccount> _accounts;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePayrollLedgerSettingsCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    public UpdatePayrollLedgerSettingsCommandValidator(IRepository<LedgerAccount> accounts)
    {
        _accounts = accounts;
        _ = RuleFor(c => c.Accounts)
            .CustomAsync(ValidateAccountsAsync);
        _ = When(c => c.WageTypeAccounts.Value is not null, () =>
            RuleFor(c => c.WageTypeAccounts.Value)
                .CustomAsync(ValidateWageTypeAccountsAsync));
    }

    private async Task ValidateAccountsAsync(IReadOnlyDictionary<string, Guid?> accounts, ValidationContext<UpdatePayrollLedgerSettingsCommand> context, CancellationToken cancellationToken)
    {
        foreach (var (field, accountId) in accounts)
        {
            if (accountId is { } id && !await _accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(field, string.Format(CultureInfo.InvariantCulture, "The selected {0} is invalid.", field.Replace('_', ' ')));
            }
        }
    }

    private async Task ValidateWageTypeAccountsAsync(IReadOnlyDictionary<string, Guid?>? accounts, ValidationContext<UpdatePayrollLedgerSettingsCommand> context, CancellationToken cancellationToken)
    {
        foreach (var (wageType, accountId) in accounts!)
        {
            var key = PayrollAccountFields.WageTypeAccounts + "." + wageType;
            if (accountId is not { } id)
            {
                context.AddFailure(key, string.Format(CultureInfo.InvariantCulture, "The {0} field must be a valid UUID.", key.Replace('_', ' ')));
            }
            else if (!await _accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key, string.Format(CultureInfo.InvariantCulture, "The selected {0} is invalid.", key.Replace('_', ' ')));
            }
        }
    }
}
