// <copyright file="ApproveCustomerReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Validates <see cref="ApproveCustomerReturnCommand"/>.
/// </summary>
public sealed class ApproveCustomerReturnCommandValidator : AbstractValidator<ApproveCustomerReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveCustomerReturnCommandValidator"/> class.
    /// </summary>
    public ApproveCustomerReturnCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
