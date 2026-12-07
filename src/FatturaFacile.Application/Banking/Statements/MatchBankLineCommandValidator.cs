// <copyright file="MatchBankLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="MatchBankLineCommand"/>: the invoice is required and is a customer or a supplier invoice of the company,
/// the difference handling is a known value.
/// </summary>
public sealed class MatchBankLineCommandValidator : AbstractValidator<MatchBankLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatchBankLineCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The customer invoice repository.</param>
    /// <param name="passiveInvoices">The supplier invoice repository.</param>
    public MatchBankLineCommandValidator(IRepository<Invoice> invoices, IRepository<PassiveInvoice> passiveInvoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        ArgumentNullException.ThrowIfNull(passiveInvoices);
        _ = RuleFor(c => c.InvoiceId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The invoice id field is required.")
            .MustAsync(async (id, cancellationToken) =>
                await invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false)
                || await passiveInvoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected invoice id is invalid.")
            .OverridePropertyName("invoice_id");

        _ = When(c => c.DifferenceHandling.Value is not null, () =>
            RuleFor(c => c.DifferenceHandling.Value)
                .Must(value => BankingVocabulary.DifferenceHandlings.Contains(value, StringComparer.Ordinal))
                .WithMessage("The selected difference handling is invalid.")
                .OverridePropertyName("difference_handling"));
    }
}
