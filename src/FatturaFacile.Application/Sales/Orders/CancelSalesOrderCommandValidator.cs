// <copyright file="CancelSalesOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="CancelSalesOrderCommand"/> with the rules of Laravel "CancelSalesOrderRequest".
/// </summary>
public sealed class CancelSalesOrderCommandValidator : AbstractValidator<CancelSalesOrderCommand>
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelSalesOrderCommandValidator"/> class.
    /// </summary>
    public CancelSalesOrderCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");
    }
}
