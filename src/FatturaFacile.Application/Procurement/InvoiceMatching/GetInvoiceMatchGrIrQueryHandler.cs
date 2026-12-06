// <copyright file="GetInvoiceMatchGrIrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="GetInvoiceMatchGrIrQuery"/>. The general ledger is not ported, so no journal entry is ever listed.
/// </summary>
/// <param name="reader">The run reader.</param>
public sealed class GetInvoiceMatchGrIrQueryHandler(InvoiceMatchReader reader) : IRequestHandler<GetInvoiceMatchGrIrQuery, InvoiceMatchGrIrDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchGrIrDto> Handle(GetInvoiceMatchGrIrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceMatchGrIrDto> HandleCoreAsync(GetInvoiceMatchGrIrQuery request, CancellationToken cancellationToken)
    {
        var run = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var zero = ProcurementDecimal.Text(0m);
        return new InvoiceMatchGrIrDto(run.Currency, ProcurementDecimal.Text(run.GrIrAmount), ProcurementDecimal.Text(run.PriceVarianceAmount), zero, zero, zero, Receipts: [], Invoice: null);
    }
}
