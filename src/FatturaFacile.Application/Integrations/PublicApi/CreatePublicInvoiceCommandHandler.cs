// <copyright file="CreatePublicInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>
/// Handles <see cref="CreatePublicInvoiceCommand"/> (Laravel "createDraft"): a standard document is stored as a draft with
/// a provisional number (the series number is assigned when it is posted); a proforma takes its own series.
/// </summary>
/// <param name="invoices">The documents.</param>
/// <param name="lines">The lines.</param>
/// <param name="issuer">The issuer of proformas.</param>
/// <param name="fiscal">The fiscal rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePublicInvoiceCommandHandler(
    IRepository<Invoice> invoices,
    InvoiceLineStore lines,
    InvoiceIssuer issuer,
    InvoiceFiscalApplier fiscal,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePublicInvoiceCommand, PublicInvoiceDto>
{
    private const string DefaultCurrency = "EUR";
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int DraftSuffixLength = 12;

    /// <inheritdoc/>
    public Task<PublicInvoiceDto> Handle(CreatePublicInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicInvoiceDto> HandleCoreAsync(CreatePublicInvoiceCommand request, CancellationToken cancellationToken)
    {
        var (today, defaultDue) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var type = request.InvoiceType ?? InvoiceTypes.Standard;
        var date = request.Date ?? today;
        var due = request.DueDate ?? (defaultDue >= date ? defaultDue : date);
        var currency = (request.Currency ?? DefaultCurrency).ToUpperInvariant();
        var clientId = request.ClientId!.Value;
        var drafts = request.Lines!
            .Select(l => new InvoiceLineDraft(l.Description!.Trim(), l.Quantity!.Value, l.UnitPrice!.Value, l.TaxRate!.Value, l.DiscountPercentage ?? 0m))
            .ToList();
        void Configure(Invoice invoice)
        {
            invoice.SetDueDate(due);
            invoice.SetNotes(request.Notes);
        }

        Invoice document;
        if (string.Equals(type, InvoiceTypes.Proforma, StringComparison.Ordinal))
        {
            document = await issuer.IssueAsync(clientId, type, date, currency, Configure, drafts, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var number = Invoice.DraftNumberPrefix + RandomNumberGenerator.GetString(Alphabet, DraftSuffixLength);
            document = new Invoice(clientId, number, type, date, currency);
            Configure(document);
            var priced = InvoiceLineStore.Price(document, drafts);
            await fiscal.ApplyAsync(document, priced, cancellationToken).ConfigureAwait(false);
            await lines.StageAsync(lines.Compose(document, drafts), cancellationToken).ConfigureAwait(false);
            await invoices.AddAsync(document, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PublicInvoiceDto.From(document);
    }
}
