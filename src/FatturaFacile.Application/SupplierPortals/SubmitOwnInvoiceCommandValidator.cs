// <copyright file="SubmitOwnInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SubmitOwnInvoiceCommand"/>.</summary>
public sealed class SubmitOwnInvoiceCommandValidator : AbstractValidator<SubmitOwnInvoiceCommand>
{
    /// <summary>The largest file accepted.</summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    /// <summary>Initializes a new instance of the <see cref="SubmitOwnInvoiceCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public SubmitOwnInvoiceCommandValidator(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.Input.InvoiceNumber).NotEmpty().MaximumLength(50);
        _ = RuleFor(c => c.Input.Date).NotNull().Must(d => d is null || d <= DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime.AddDays(1)));
        _ = RuleFor(c => c.Input.DueDate).Must((c, due) => due is null || c.Input.Date is null || due >= c.Input.Date);
        _ = RuleFor(c => c.Input.TotalNet).GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.Input.TotalTax).GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.Input.TotalAmount).GreaterThan(0m);
        _ = RuleFor(c => c.Input.Currency).Length(3).When(c => !string.IsNullOrEmpty(c.Input.Currency));
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000);
        _ = RuleFor(c => c.Input.Content)
            .Must(content => content.Length is > 0 and <= MaxBytes)
            .OverridePropertyName("file");
    }
}
