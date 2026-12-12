// <copyright file="UpdateBankAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Validates <see cref="UpdateBankAccountCommand"/>, worded like the Laravel "StoreBankAccountRequest" of a PUT.
/// </summary>
public sealed class UpdateBankAccountCommandValidator : AbstractValidator<UpdateBankAccountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateBankAccountCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateBankAccountCommandValidator(BankAccountLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => BankAccountRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
