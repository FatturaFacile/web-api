// <copyright file="MatchPaymentImportLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Validates <see cref="MatchPaymentImportLineCommand"/>: the invoice is required and must exist.
/// </summary>
public sealed class MatchPaymentImportLineCommandValidator : AbstractValidator<MatchPaymentImportLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatchPaymentImportLineCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The invoice repository.</param>
    public MatchPaymentImportLineCommandValidator(IRepository<Invoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        _ = RuleFor(c => c.InvoiceId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The invoice id field is required.")
            .MustAsync(async (id, cancellationToken) => await invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected invoice id is invalid.")
            .OverridePropertyName("invoice_id");
    }
}
