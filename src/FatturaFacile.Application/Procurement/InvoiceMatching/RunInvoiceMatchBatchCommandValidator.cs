// <copyright file="RunInvoiceMatchBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="RunInvoiceMatchBatchCommand"/> (Laravel "RunInvoiceMatchBatchRequest").
/// </summary>
public sealed class RunInvoiceMatchBatchCommandValidator : AbstractValidator<RunInvoiceMatchBatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunInvoiceMatchBatchCommandValidator"/> class.
    /// </summary>
    public RunInvoiceMatchBatchCommandValidator()
    {
        _ = RuleFor(c => c.Limit)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The limit field must be at least 1.")
            .LessThanOrEqualTo(InvoiceMatchBatchRunner.MaxLimit)
            .WithMessage("The limit field must not be greater than 500.")
            .When(c => c.Limit is not null)
            .OverridePropertyName("limit");
    }
}
