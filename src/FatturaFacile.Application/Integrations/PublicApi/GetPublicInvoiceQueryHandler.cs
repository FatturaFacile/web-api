// <copyright file="GetPublicInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Handles <see cref="GetPublicInvoiceQuery"/>.</summary>
/// <param name="invoices">The documents.</param>
/// <param name="lines">The lines.</param>
/// <param name="installments">The instalments.</param>
/// <param name="transmissions">The SDI documents.</param>
public sealed class GetPublicInvoiceQueryHandler(
    IRepository<Invoice> invoices,
    InvoiceLineStore lines,
    IRepository<InvoiceInstallment> installments,
    IRepository<FpaDocument> transmissions)
    : IRequestHandler<GetPublicInvoiceQuery, PublicInvoiceDetailDto>
{
    /// <inheritdoc/>
    public Task<PublicInvoiceDetailDto> Handle(GetPublicInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PublicInvoiceDetailDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw IntegrationsErrors.DocumentNotFound();
        var items = await lines.ListAsync(id, cancellationToken).ConfigureAwait(false);
        var schedule = await installments.ListAsync(i => i.InvoiceId == id, cancellationToken).ConfigureAwait(false);
        var sdi = (await transmissions.ListAsync(d => d.InvoiceId == id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(d => d.CreatedAt)
            .ThenByDescending(d => d.Id)
            .FirstOrDefault();
        return new PublicInvoiceDetailDto(PublicInvoiceDto.From(invoice))
        {
            DocumentType = invoice.DocumentType,
            SplitPayment = invoice.SplitPayment,
            ReverseCharge = invoice.ReverseCharge,
            Notes = invoice.Notes,
            Lines = [.. items.Select(i => new PublicInvoiceLineDto(i.Description, i.Quantity, i.UnitPrice, i.TaxRate, i.DiscountPercentage, i.LineTotal))],
            Installments = [.. schedule.OrderBy(i => i.Sequence).Select(i => new PublicInstallmentDto(i.Sequence, i.DueDate, i.Amount))],
            Sdi = sdi is null ? null : new PublicSdiDto(sdi.Status, sdi.SdiIdentifier, sdi.FileName, sdi.TransmittedAt),
        };
    }
}
