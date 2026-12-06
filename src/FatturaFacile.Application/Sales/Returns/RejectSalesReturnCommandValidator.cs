// <copyright file="RejectSalesReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Validates <see cref="RejectSalesReturnCommand"/> with the rules of Laravel "RejectSalesReturnRequest".
/// </summary>
public sealed class RejectSalesReturnCommandValidator : AbstractValidator<RejectSalesReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectSalesReturnCommandValidator"/> class.
    /// </summary>
    public RejectSalesReturnCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .MaximumLength(SalesReturn.RejectionReasonMaxLength)
            .WithMessage("The reason field must not be greater than 1000 characters.")
            .OverridePropertyName("reason");
    }
}
