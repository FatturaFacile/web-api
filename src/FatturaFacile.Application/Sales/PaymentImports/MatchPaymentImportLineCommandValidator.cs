// <copyright file="MatchPaymentImportLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Validates <see cref="MatchPaymentImportLineCommand"/>: the invoice is required and must exist. The invoice is only looked up
/// for a line that exists, so that a line of another company is not found instead of being refused for its invoice.
/// </summary>
public sealed class MatchPaymentImportLineCommandValidator : AbstractValidator<MatchPaymentImportLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatchPaymentImportLineCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The invoice repository.</param>
    /// <param name="lines">The lines of the imports.</param>
    public MatchPaymentImportLineCommandValidator(IRepository<Invoice> invoices, IRepository<PaymentImportLine> lines)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        ArgumentNullException.ThrowIfNull(lines);
        _ = RuleFor(c => c.InvoiceId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The invoice id field is required.")
            .MustAsync(async (command, id, cancellationToken) =>
                !await lines.AnyAsync(l => l.Id == command.LineId && l.PaymentImportId == command.ImportId, cancellationToken).ConfigureAwait(false)
                || await invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected invoice id is invalid.")
            .OverridePropertyName("invoice_id");
    }
}
