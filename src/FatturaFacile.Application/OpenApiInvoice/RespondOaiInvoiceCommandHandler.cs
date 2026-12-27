// <copyright file="RespondOaiInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RespondOaiInvoiceCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="refresher">The refresher.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RespondOaiInvoiceCommandHandler(
    OaiStore store,
    OaiGatewayClient gateway,
    OaiInvoices invoices,
    OaiInvoiceRefresher refresher,
    IUnitOfWork unitOfWork) : IRequestHandler<RespondOaiInvoiceCommand, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(RespondOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiInvoiceDto> HandleCoreAsync(RespondOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        var row = await invoices.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Country, OaiCountries.France, StringComparison.Ordinal) || row.RemoteId is not { } remoteId)
        {
            throw OaiErrors.ResponseNotSupported();
        }

        var payload = OaiPayloadFields.ForInvoiceResponse(request.Body);
        var target = gateway.Open(await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));
        _ = await gateway.SendAsync(target, OaiGatewayRequest.RespondFrenchInvoice(remoteId, payload), cancellationToken).ConfigureAwait(false);
        await invoices.RecordResponseAsync(row, payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await refresher.RefreshAsync(row, cancellationToken).ConfigureAwait(false);
        }
        catch (OaiException)
        {
            // The response was accepted: a failed reading must not turn it into an error.
        }

        return await invoices.DetailAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
