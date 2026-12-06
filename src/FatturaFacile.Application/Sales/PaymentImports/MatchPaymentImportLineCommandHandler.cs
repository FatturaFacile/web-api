// <copyright file="MatchPaymentImportLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Handles <see cref="MatchPaymentImportLineCommand"/> (Laravel "ImportBankPayments::matchManually"): a credit that was
/// already matched is refused (422 on "line"), otherwise it is booked as a payment of the invoice; unlike the automatic
/// matching, a payment that cannot be recorded fails the request.
/// </summary>
/// <param name="imports">The import repository.</param>
/// <param name="lines">The credit repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="booker">The service that books a credit as a payment.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MatchPaymentImportLineCommandHandler(
    IRepository<PaymentImport> imports,
    IRepository<PaymentImportLine> lines,
    IRepository<Invoice> invoices,
    PaymentImportBooker booker,
    PaymentImportAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MatchPaymentImportLineCommand, PaymentImportLineDto>
{
    /// <summary>
    /// The error key of a credit that was already matched.
    /// </summary>
    public const string LineField = "line";

    /// <inheritdoc/>
    public Task<PaymentImportLineDto> Handle(MatchPaymentImportLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentImportLineDto> HandleCoreAsync(MatchPaymentImportLineCommand command, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(command.LineId, cancellationToken).ConfigureAwait(false);
        if (line is null || line.PaymentImportId != command.ImportId)
        {
            throw EntityNotFoundException.For(nameof(PaymentImportLine), command.LineId);
        }

        var invoiceId = command.InvoiceId.Value!.Value;
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        if (line.IsMatched)
        {
            throw RequestValidationException.ForField(LineField, "This line has already been matched.");
        }

        var payment = await booker.RecordAsync(invoice, line, entryReference: null, cancellationToken).ConfigureAwait(false);
        line.Match(invoice.Id, payment.Id);
        lines.Update(line);
        var paymentImport = await imports.GetByIdAsync(command.ImportId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentImport), command.ImportId);
        paymentImport.CountMatch();
        imports.Update(paymentImport);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Map(line);
    }
}
