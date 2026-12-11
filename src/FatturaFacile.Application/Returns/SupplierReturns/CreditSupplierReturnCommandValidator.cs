// <copyright file="CreditSupplierReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Validates <see cref="CreditSupplierReturnCommand"/> (Laravel "SupplierReturnCreditRequest").
/// </summary>
public sealed class CreditSupplierReturnCommandValidator : AbstractValidator<CreditSupplierReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreditSupplierReturnCommandValidator"/> class.
    /// </summary>
    public CreditSupplierReturnCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Amount(failures, "credit_received", command.CreditReceived, Presence.Required, 0m, SupplierReturn.MaxCredit);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
