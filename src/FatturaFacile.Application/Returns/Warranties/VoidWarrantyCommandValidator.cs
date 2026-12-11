// <copyright file="VoidWarrantyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Validates <see cref="VoidWarrantyCommand"/> (Laravel "ReasonRequest").
/// </summary>
public sealed class VoidWarrantyCommandValidator : AbstractValidator<VoidWarrantyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VoidWarrantyCommandValidator"/> class.
    /// </summary>
    public VoidWarrantyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, Warranty.TextMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
