// <copyright file="InvoiceCustomsDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="InvoiceCustomsDossierCommand"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="charges">The charges.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
public sealed class InvoiceCustomsDossierCommandHandler(CustomsDossierStore store, IRepository<CustomsDossierCharge> charges, IRepository<Contact> contacts, InvoiceIssuer issuer, InvoiceCompletion completion)
    : IRequestHandler<InvoiceCustomsDossierCommand, CustomsDossierInvoiceDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierInvoiceDto> Handle(InvoiceCustomsDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private const int DueDays = 30;

    private async Task<CustomsDossierInvoiceDto> HandleCoreAsync(InvoiceCustomsDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var open = (await store.ChargesAsync(dossier.Id, cancellationToken).ConfigureAwait(false))
            .Where(c => c.Kind == CustomsChargeKinds.Revenue && c.InvoiceId is null)
            .ToList();
        if (open.Count == 0)
        {
            throw CustomsErrors.NothingToBill();
        }

        if (open.Exists(c => c.TaxRate is null))
        {
            throw CustomsErrors.RevenueWithoutTaxRate();
        }

        var contact = await contacts.GetByIdAsync(dossier.CustomerContactId, cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.InvalidReference("customer_contact_id");
        var date = request.Date.Value!.Value;
        var drafts = open.Select(c => new InvoiceLineDraft(c.Description, 1m, c.Amount, c.TaxRate!.Value)).ToList();
        var invoice = await issuer.IssueAsync(
            dossier.CustomerContactId,
            InvoiceTypes.Standard,
            date,
            dossier.Currency,
            created =>
            {
                created.SetNotes("Dossier " + dossier.DossierNumber);
                created.SetDueDate(date.AddDays(DueDays));
                created.SetLocale(contact.DocumentLanguage);
            },
            drafts,
            cancellationToken).ConfigureAwait(false);

        foreach (var billed in open)
        {
            var tracked = await charges.GetByIdAsync(billed.Id, cancellationToken).ConfigureAwait(false) ?? billed;
            tracked.InvoiceId = invoice.Id;
        }

        dossier.Status = CustomsDossierStatuses.Invoiced;
        _ = await completion.CompleteAsync(invoice, "invoiced_from_customs_dossier", dossier.Id, cancellationToken).ConfigureAwait(false);
        return new CustomsDossierInvoiceDto(invoice.Id, invoice.InvoiceNumber, invoice.TotalGross);
    }
}
