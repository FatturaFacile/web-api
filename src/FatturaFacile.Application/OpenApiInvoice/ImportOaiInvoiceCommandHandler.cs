// <copyright file="ImportOaiInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ImportOaiInvoiceCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportOaiInvoiceCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiInvoices invoices, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportOaiInvoiceCommand, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(ImportOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Body, cancellationToken);
    }

    private async Task<OaiInvoiceDto> HandleCoreAsync(JsonObject body, CancellationToken cancellationToken)
    {
        var target = gateway.Open(await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.ImportItalianInvoice(OaiPayloadFields.ForImport(body)), cancellationToken).ConfigureAwait(false);
        var (row, _) = await invoices.UpsertAsync(OaiCountries.Italy, reply.Record, OaiInvoiceEventSources.Api, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiInvoiceDto>(row);
    }
}
