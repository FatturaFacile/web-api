// <copyright file="TransmitInvoicesToSdiCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="TransmitInvoicesToSdiCommand"/>. An invoice of another tenant is simply not found.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="metadataStore">The SDI state of the invoices.</param>
/// <param name="loader">Reads an invoice.</param>
/// <param name="transmitter">Sends it.</param>
public sealed class TransmitInvoicesToSdiCommandHandler(
    IRepository<Invoice> invoices,
    IRepository<SdiInvoiceMetadata> metadataStore,
    FatturaPaSourceLoader loader,
    SdiInvoiceTransmitter transmitter)
    : IRequestHandler<TransmitInvoicesToSdiCommand, SdiBulkResultDto>
{
    private const string NotFoundMessage = "Invoice not found.";

    /// <inheritdoc />
    public Task<SdiBulkResultDto> Handle(TransmitInvoicesToSdiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceIds ?? [], cancellationToken);
    }

    private static SdiBulkItemDto Failure(string id, string? number, string? sdiStatus, IReadOnlyList<string> errors) =>
        new(id, number, SdiBulkItemDto.Failed, sdiStatus, errors);

    private async Task<SdiBulkResultDto> HandleCoreAsync(IReadOnlyList<string> ids, CancellationToken cancellationToken)
    {
        var results = new List<SdiBulkItemDto>(ids.Count);
        foreach (var id in ids)
        {
            results.Add(await SendOneAsync(id, cancellationToken).ConfigureAwait(false));
        }

        var sent = results.Count(r => string.Equals(r.Status, SdiBulkItemDto.Sent, StringComparison.Ordinal));
        return new SdiBulkResultDto(sent, results.Count - sent, results);
    }

    private async Task<SdiBulkItemDto> SendOneAsync(string requested, CancellationToken cancellationToken)
    {
        var id = Guid.Parse(requested);
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (invoice is null)
        {
            return Failure(requested, number: null, sdiStatus: null, [NotFoundMessage]);
        }

        var number = invoice.InvoiceNumber;
        try
        {
            var source = await loader.LoadAsync(id, cancellationToken).ConfigureAwait(false);
            var outcome = await transmitter.SendAsync(source, cancellationToken).ConfigureAwait(false);
            return new SdiBulkItemDto(requested, number, SdiBulkItemDto.Sent, outcome.Metadata.SdiStatus, []);
        }
        catch (RequestValidationException validation)
        {
            return Failure(requested, number, sdiStatus: null, [.. validation.Errors.Values.SelectMany(messages => messages)]);
        }
        catch (DomainException failure)
        {
            var state = await metadataStore.ListAsync(m => m.InvoiceId == id, cancellationToken).ConfigureAwait(false);
            return Failure(requested, number, state.Count > 0 ? state[0].SdiStatus : null, [failure.Message]);
        }
    }
}
