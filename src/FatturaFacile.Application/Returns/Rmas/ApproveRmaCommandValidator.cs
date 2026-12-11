// <copyright file="ApproveRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="ApproveRmaCommand"/> (Laravel "RmaApproveRequest").
/// </summary>
public sealed class ApproveRmaCommandValidator : AbstractValidator<ApproveRmaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveRmaCommandValidator"/> class.
    /// </summary>
    public ApproveRmaCommandValidator()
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
