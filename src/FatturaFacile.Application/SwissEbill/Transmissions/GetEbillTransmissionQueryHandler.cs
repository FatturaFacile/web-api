// <copyright file="GetEbillTransmissionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="GetEbillTransmissionQuery"/>.
/// </summary>
/// <param name="store">The transmissions.</param>
/// <param name="events">The event trail.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
public sealed class GetEbillTransmissionQueryHandler(
    EbillTransmissionStore store,
    IRepository<EbillTransmissionEvent> events,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts)
    : IRequestHandler<GetEbillTransmissionQuery, EbillTransmissionDto>
{
    /// <inheritdoc />
    public Task<EbillTransmissionDto> Handle(GetEbillTransmissionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillTransmissionDto> HandleCoreAsync(GetEbillTransmissionQuery request, CancellationToken cancellationToken)
    {
        var transmission = await store.RequireAsync(request.TransmissionId, cancellationToken).ConfigureAwait(false);
        var id = transmission.Id;
        var trail = await events.ListAsync(e => e.TransmissionId == id, cancellationToken).ConfigureAwait(false);
        var invoice = await invoices.GetByIdAsync(transmission.InvoiceId, cancellationToken).ConfigureAwait(false);
        var contact = transmission.ContactId is { } contactId
            ? await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false)
            : null;
        return EbillTransmissionPresenter.Present(transmission) with
        {
            InvoiceNumber = invoice?.InvoiceNumber,
            CustomerName = contact is null ? null : EbillInvoiceData.DisplayName(contact),
            Events = EbillTransmissionPresenter.Timeline(trail),
        };
    }
}
