// <copyright file="PreflightSdiInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="PreflightSdiInvoiceQuery"/>.
/// </summary>
/// <param name="loader">Reads the invoice.</param>
/// <param name="documents">The envelopes, for the duplicate check.</param>
public sealed class PreflightSdiInvoiceQueryHandler(FatturaPaSourceLoader loader, IRepository<FpaDocument> documents)
    : IRequestHandler<PreflightSdiInvoiceQuery, SdiPreflightDto>
{
    private const string Progressive = "00000";

    /// <inheritdoc />
    public Task<SdiPreflightDto> Handle(PreflightSdiInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdiPreflightDto> HandleCoreAsync(PreflightSdiInvoiceQuery request, CancellationToken cancellationToken)
    {
        var source = await loader.LoadAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        var xml = FatturaPaWriter.Build(source, Progressive);
        var result = FatturaPaCongruityValidator.Validate(xml);
        if (source.ExcludedFromSdi)
        {
            result.Error("INTERNAL", string.Empty, ("message", SdiErrors.InternalDocument));
        }

        // 00404: a document with the same number and date already reached its recipient.
        var number = source.Invoice.InvoiceNumber;
        var date = source.Invoice.Date;
        string[] arrived = [FpaStatuses.Delivered, FpaStatuses.Undelivered, FpaStatuses.DeadlinePassed, FpaStatuses.TransmittedAttested, FpaStatuses.PaAccepted];
        if (await documents
            .AnyAsync(d => d.Direction == FpaDirections.Outbound && d.DocumentNumber == number && d.DocumentDate == date && arrived.Contains(d.Status), cancellationToken)
            .ConfigureAwait(false))
        {
            result.Error("00404", "DatiGeneraliDocumento", ("number", number), ("date", FatturaPaText.Date(date)));
        }

        foreach (var message in FatturaPaSchemaValidator.Errors(xml))
        {
            result.Error("XSD", string.Empty, ("message", message));
        }

        return new SdiPreflightDto(xml, result.Errors.Count == 0, result.Errors, result.Warnings);
    }
}
