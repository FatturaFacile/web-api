// <copyright file="ApplyCreditNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Validates <see cref="ApplyCreditNoteCommand"/> with the rules of Laravel "ApplyCreditNoteRequest".
/// </summary>
public sealed class ApplyCreditNoteCommandValidator : AbstractValidator<ApplyCreditNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplyCreditNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The invoice repository.</param>
    public ApplyCreditNoteCommandValidator(IRepository<Invoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);

        _ = RuleFor(c => c.TargetInvoiceId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The target invoice id field is required.")
            .MustAsync(async (id, cancellationToken) => await invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected target invoice id is invalid.")
            .OverridePropertyName("target_invoice_id");

        _ = RuleFor(c => c.Amount.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The amount field must be greater than 0.")
            .Must(value => decimal.Round(value!.Value, 2, MidpointRounding.AwayFromZero) == value)
            .WithMessage("The amount field must have 0-2 decimal places.")
            .OverridePropertyName("amount");
    }
}
