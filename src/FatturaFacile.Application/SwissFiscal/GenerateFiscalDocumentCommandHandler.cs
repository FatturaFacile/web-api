// <copyright file="GenerateFiscalDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Handles <see cref="GenerateFiscalDocumentCommand"/>: the FatturaPA file of the invoice, checked against the schema.
/// </summary>
/// <param name="invoices">The invoices of the current tenant.</param>
/// <param name="loader">Reads what the file needs.</param>
public sealed class GenerateFiscalDocumentCommandHandler(IRepository<Invoice> invoices, FatturaPaSourceLoader loader)
    : IRequestHandler<GenerateFiscalDocumentCommand, FiscalDocumentFile>
{
    /// <summary>The message of an invoice the tenant does not have.</summary>
    public const string UnknownInvoiceMessage = "Unknown invoice.";

    private const int ReportedErrors = 5;

    /// <inheritdoc />
    public Task<FiscalDocumentFile> Handle(GenerateFiscalDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId ?? Guid.Empty, cancellationToken);
    }

    private async Task<FiscalDocumentFile> HandleCoreAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        if (!await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
        {
            throw SwissFiscalErrors.Violation(UnknownInvoiceMessage);
        }

        var source = await loader.LoadAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        var xml = FatturaPaWriter.Build(source);
        var errors = FatturaPaSchemaValidator.Errors(xml);
        return errors.Count == 0
            ? new FiscalDocumentFile($"fattura-{invoiceId}.xml", xml)
            : throw SwissFiscalErrors.Violation("The FatturaPA XML violates the schema: " + string.Join(" | ", errors.Take(ReportedErrors)));
    }
}
