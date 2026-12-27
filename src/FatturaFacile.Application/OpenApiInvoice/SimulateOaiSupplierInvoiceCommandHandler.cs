// <copyright file="SimulateOaiSupplierInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SimulateOaiSupplierInvoiceCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SimulateOaiSupplierInvoiceCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiInvoices invoices, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<SimulateOaiSupplierInvoiceCommand, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(SimulateOaiSupplierInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiInvoiceDto> HandleCoreAsync(SimulateOaiSupplierInvoiceCommand request, CancellationToken cancellationToken)
    {
        var body = new JsonObject { ["fiscal_id"] = request.FiscalId };
        if (!string.IsNullOrEmpty(request.Invoice))
        {
            body["invoice"] = request.Invoice;
        }

        var target = gateway.Open(await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.SimulateSupplierInvoice(body), cancellationToken).ConfigureAwait(false);
        var (row, _) = await invoices.UpsertAsync(OaiCountries.Italy, reply.Record, OaiInvoiceEventSources.Api, cancellationToken).ConfigureAwait(false);
        row.Simulated = true;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiInvoiceDto>(row);
    }
}
