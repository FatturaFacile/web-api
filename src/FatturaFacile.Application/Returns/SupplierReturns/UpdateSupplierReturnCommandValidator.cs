// <copyright file="UpdateSupplierReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Validates <see cref="UpdateSupplierReturnCommand"/> (Laravel "SupplierReturnRequest" on PUT: every field is optional, but filled when sent).
/// </summary>
public sealed class UpdateSupplierReturnCommandValidator : AbstractValidator<UpdateSupplierReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSupplierReturnCommandValidator"/> class.
    /// </summary>
    public UpdateSupplierReturnCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            SupplierReturnRules.Check(failures, command, Presence.RequiredWhenSent);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
