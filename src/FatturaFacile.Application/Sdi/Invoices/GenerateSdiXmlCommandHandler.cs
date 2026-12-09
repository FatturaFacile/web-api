// <copyright file="GenerateSdiXmlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="GenerateSdiXmlCommand"/>. A file name is never consumed twice for the same invoice.
/// </summary>
/// <param name="loader">Reads the invoice.</param>
/// <param name="metadataStore">The SDI state of the invoices.</param>
/// <param name="sequence">The progressive sequence.</param>
public sealed class GenerateSdiXmlCommandHandler(
    FatturaPaSourceLoader loader,
    IRepository<SdiInvoiceMetadata> metadataStore,
    ISdiProgressiveSequence sequence)
    : IRequestHandler<GenerateSdiXmlCommand, GeneratedSdiXmlDto>
{
    /// <inheritdoc />
    public Task<GeneratedSdiXmlDto> Handle(GenerateSdiXmlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeneratedSdiXmlDto> HandleCoreAsync(GenerateSdiXmlCommand request, CancellationToken cancellationToken)
    {
        var source = await loader.LoadAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        var invoiceId = source.Invoice.Id;
        var existing = (await metadataStore.ListAsync(m => m.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null && SdiInvoiceStatuses.IsLocked(existing.SdiStatus))
        {
            throw SdiErrors.AlreadySent(existing.SdiStatus);
        }

        SdiMasterDataRules.EnsureComplete(source);

        var fileName = existing?.FileName
            ?? SdiFileNames.ForInvoice(source.Tenant, await sequence.NextAsync(source.Tenant.Id, cancellationToken).ConfigureAwait(false));
        var xml = FatturaPaWriter.Build(source, SdiFileNames.ProgressiveOf(fileName));
        var errors = FatturaPaSchemaValidator.Errors(xml);

        var metadata = existing is null ? null : await metadataStore.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (metadata is null)
        {
            metadata = new SdiInvoiceMetadata(invoiceId);
            metadata.AssignTenant(source.Invoice.TenantId);
            await metadataStore.AddAsync(metadata, cancellationToken).ConfigureAwait(false);
        }

        if (request.KeepDraft)
        {
            metadata.RecordDraft(source.TransmissionFormat, fileName, xml);
        }
        else
        {
            metadata.RecordGenerated(source.TransmissionFormat, fileName, xml);
        }

        return new GeneratedSdiXmlDto(invoiceId, fileName, metadata.SdiStatus, metadata.TransmissionFormat, errors.Count == 0, errors) { Xml = xml };
    }
}
