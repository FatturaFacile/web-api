// <copyright file="EmitInstallmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DownPayments;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Validates <see cref="EmitInstallmentCommand"/> (Laravel "EmitInstallmentRequest").
/// </summary>
public sealed class EmitInstallmentCommandValidator : AbstractValidator<EmitInstallmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmitInstallmentCommandValidator"/> class.
    /// </summary>
    public EmitInstallmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "date", command.Date, Presence.Optional);
            _ = ContractRules.Filled(failures, "due_date", command.DueDate, Presence.Optional);
            _ = ContractRules.Filled(failures, "payment_date", command.PaymentDate, Presence.Optional);
            ContractRules.OneOf(failures, "payment_account", command.PaymentAccount, Presence.Optional, PaymentAccounts.All);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
