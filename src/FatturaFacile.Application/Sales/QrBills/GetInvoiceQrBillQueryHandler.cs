// <copyright file="GetInvoiceQrBillQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.QrBills;

/// <summary>
/// Handles <see cref="GetInvoiceQrBillQuery"/>. The only change it may store is the reference printed on the slip.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="factory">Builds the bill.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetInvoiceQrBillQueryHandler(IRepository<Invoice> invoices, InvoiceQrBillFactory factory, IUnitOfWork unitOfWork)
    : IRequestHandler<GetInvoiceQrBillQuery, InvoiceQrBillSlipDto>
{
    /// <inheritdoc />
    public Task<InvoiceQrBillSlipDto> Handle(GetInvoiceQrBillQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId, cancellationToken);
    }

    private static List<string> Lines(SwissQrBillAddress address) =>
        [address.Name, $"{address.Street} {address.HouseNumber}".Trim(), $"{address.PostalCode} {address.Town}".Trim()];

    private async Task<InvoiceQrBillSlipDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        var bill = await factory.BuildAsync(invoice, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var slip = bill.Request;
        var reference = slip.Reference.Length > 0 ? slip.Reference : null;
        var amount = slip.Amount ?? 0m;
        return new InvoiceQrBillSlipDto(
            bill.Payload,
            QrBillSvg.Render(bill.Modules),
            QrBillPng.Base64Image(bill.Modules),
            slip.ReferenceType,
            reference,
            slip.Account,
            slip.Currency,
            amount,
            SwissQrBillSvgRenderer.FormatIban(slip.Account),
            reference is null ? null : SwissQrBillSvgRenderer.FormatReference(slip.ReferenceType, reference),
            SwissQrBillSvgRenderer.FormatAmount(amount),
            Lines(slip.Creditor),
            slip.Debtor is null ? null : Lines(slip.Debtor),
            slip.UnstructuredMessage)
        {
            FileName = $"qr-bill-{invoice.InvoiceNumber.Replace('/', '-').Replace('\\', '-')}.svg",
        };
    }
}
