// <copyright file="CreateSupplierReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Validates <see cref="CreateSupplierReturnCommand"/> (Laravel "SupplierReturnRequest" on POST).
/// </summary>
public sealed class CreateSupplierReturnCommandValidator : AbstractValidator<CreateSupplierReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSupplierReturnCommandValidator"/> class.
    /// </summary>
    public CreateSupplierReturnCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            SupplierReturnRules.Check(failures, command, Presence.Required);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
