// <copyright file="DispatchEbillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Validates <see cref="DispatchEbillCommand"/>.</summary>
public sealed class DispatchEbillCommandValidator : AbstractValidator<DispatchEbillCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DispatchEbillCommandValidator"/> class.</summary>
    public DispatchEbillCommandValidator()
    {
        _ = RuleFor(c => c.InvoiceId).NotNull().WithName("invoice_id").WithMessage("The invoice id field is required.");
    }
}
