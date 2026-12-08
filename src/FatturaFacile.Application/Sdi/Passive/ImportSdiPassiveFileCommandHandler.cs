// <copyright file="ImportSdiPassiveFileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sdi.Passive;

/// <summary>
/// Handles <see cref="ImportSdiPassiveFileCommand"/>. A file that is not a FatturaPA document is refused.
/// </summary>
/// <param name="envelope">Opens signed files.</param>
/// <param name="receiver">Registers the received invoices.</param>
/// <param name="assembler">Presents them.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportSdiPassiveFileCommandHandler(
    IP7mReader envelope,
    PassiveInvoiceReceiver receiver,
    PassiveInvoiceAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportSdiPassiveFileCommand, SdiPassiveImportDto>
{
    private const string SignedExtension = ".p7m";

    /// <inheritdoc />
    public Task<SdiPassiveImportDto> Handle(ImportSdiPassiveFileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdiPassiveImportDto> HandleCoreAsync(ImportSdiPassiveFileCommand request, CancellationToken cancellationToken)
    {
        var opened = envelope.Open(request.Content!.Value);
        var preview = FatturaPaHtmlRenderer.Render(opened.Xml);
        if (string.Equals(request.PreviewOnly, "1", StringComparison.Ordinal) || string.Equals(request.PreviewOnly, "true", StringComparison.OrdinalIgnoreCase))
        {
            return new SdiPassiveImportDto(Invoices: null, opened.SignatureVerified, preview);
        }

        var fileName = request.FileName!;
        if (fileName.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase))
        {
            fileName = fileName[..^SignedExtension.Length];
        }

        var results = await receiver.ReceiveAsync(opened.Xml, fileName, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var invoices = new List<ReceivedPassiveInvoiceDto>();
        foreach (var result in results)
        {
            var invoice = await assembler.AssembleAsync(result.Invoice, cancellationToken).ConfigureAwait(false);
            invoices.Add(new ReceivedPassiveInvoiceDto(result.Duplicate, invoice));
        }

        return new SdiPassiveImportDto(invoices, opened.SignatureVerified, preview);
    }
}
