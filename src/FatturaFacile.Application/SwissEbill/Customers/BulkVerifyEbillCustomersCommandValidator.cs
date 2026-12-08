// <copyright file="BulkVerifyEbillCustomersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Validates <see cref="BulkVerifyEbillCustomersCommand"/>.
/// </summary>
public sealed class BulkVerifyEbillCustomersCommandValidator : AbstractValidator<BulkVerifyEbillCustomersCommand>
{
    private const int MaxCustomers = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkVerifyEbillCustomersCommandValidator"/> class.
    /// </summary>
    public BulkVerifyEbillCustomersCommandValidator()
    {
        _ = RuleFor(c => c.CustomerIds)
            .Must(ids => ids.Count <= MaxCustomers)
            .WithMessage("The customer ids field must not have more than 5000 items.")
            .OverridePropertyName("customer_ids");
    }
}
