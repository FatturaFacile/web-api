// <copyright file="GenerateSupplierIntegrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sdi.Integration;

/// <summary>
/// Handles <see cref="GenerateSupplierIntegrationCommand"/>: detects the type and issues the self-invoice.
/// </summary>
/// <param name="passiveInvoices">The received invoices.</param>
/// <param name="lines">Their lines.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="sender">Issues the self-invoice.</param>
public sealed class GenerateSupplierIntegrationCommandHandler(
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<PassiveInvoiceLine> lines,
    IRepository<Contact> contacts,
    ITenantCalendar calendar,
    ISender sender)
    : IRequestHandler<GenerateSupplierIntegrationCommand, InvoiceDto>
{
    private const decimal DefaultRate = 22m;

    /// <inheritdoc />
    public Task<InvoiceDto> Handle(GenerateSupplierIntegrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDto> HandleCoreAsync(GenerateSupplierIntegrationCommand request, CancellationToken cancellationToken)
    {
        var source = await passiveInvoices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), request.Id);
        var supplier = await contacts.GetByIdAsync(source.SupplierId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.PassiveInvoiceId == source.Id, cancellationToken).ConfigureAwait(false);

        var reason = SupplierIntegrationDetector.IsCandidate(supplier?.Country, rows)
            ? "Indicate whether the supply is goods or services to generate the integration."
            : "No integration self-invoice is due for this supplier invoice.";
        var type = SupplierIntegrationDetector.Detect(supplier?.Country, rows, request.SupplyKind)
            ?? throw RequestValidationException.ForField("supply_kind", reason);

        var date = request.Date ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var command = new CreateSelfInvoiceCommand(source.Id, type, date, request.TaxRate ?? DefaultRate, request.VatNature, request.Description, request.Notes);
        return await sender.Send(command, cancellationToken).ConfigureAwait(false);
    }
}
