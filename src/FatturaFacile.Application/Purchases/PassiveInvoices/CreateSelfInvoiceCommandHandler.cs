// <copyright file="CreateSelfInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Handles <see cref="CreateSelfInvoiceCommand"/> (Laravel "CreateSelfInvoice"): only the types that start from a received
/// invoice are accepted (422 on "document_type"), one document of each type exists per received invoice, the document is
/// numbered on the gapless "self_invoice" series and is issued at once. No receivable is opened. The Italian fiscal engine
/// and the ledger posting are not ported.
/// </summary>
/// <param name="passiveInvoices">The received document repository.</param>
/// <param name="invoices">The sales invoice repository.</param>
/// <param name="issuer">The invoice issuing service.</param>
/// <param name="assembler">The invoice DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSelfInvoiceCommandHandler(
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<Invoice> invoices,
    InvoiceIssuer issuer,
    InvoiceAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSelfInvoiceCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(CreateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Configure(Invoice invoice, PassiveInvoice source, CreateSelfInvoiceCommand command)
    {
        invoice.SetFiscalFlags(Invoice.JurisdictionItaly, splitPayment: false, reverseCharge: false);
        invoice.SetNotes(command.Notes);
        invoice.MarkSelfInvoice(command.DocumentType!, source.Id, string.IsNullOrWhiteSpace(command.VatNature) ? null : command.VatNature);
        if (source.ExchangeRate is { } rate)
        {
            invoice.SetExchangeRate(rate, InvoiceExchangeRateSources.Document);
        }
    }

    private async Task<InvoiceDto> HandleCoreAsync(CreateSelfInvoiceCommand command, CancellationToken cancellationToken)
    {
        var source = await passiveInvoices.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), command.Id);
        var type = command.DocumentType!;
        if (!FiscalDocumentTypes.CanStartFromPassiveInvoice(type))
        {
            throw RequestValidationException.ForField("document_type", $"{type} cannot be created from a received invoice.");
        }

        if (await invoices.AnyAsync(i => i.SourcePassiveInvoiceId == source.Id && i.DocumentType == type, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("document_type", $"A {type} already exists for this received invoice.");
        }

        var description = command.Description ?? $"{FiscalDocumentTypes.Describe(type)} {source.InvoiceNumber}";
        var drafts = new List<InvoiceLineDraft> { new(description, 1m, source.TotalNet, command.TaxRate!.Value) };
        var invoice = await issuer.IssueAsync(
            source.SupplierId,
            InvoiceTypes.Standard,
            command.Date!.Value,
            source.Currency,
            created => Configure(created, source, command),
            drafts,
            cancellationToken,
            FiscalDocumentTypes.SeriesOf(type)).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
