// <copyright file="ClassifyPreviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="ClassifyPreviewQuery"/>.</summary>
/// <param name="passiveInvoices">The supplier invoices.</param>
/// <param name="classifier">The classifier.</param>
public sealed class ClassifyPreviewQueryHandler(IRepository<PassiveInvoice> passiveInvoices, SelfInvoiceClassifier classifier)
    : IRequestHandler<ClassifyPreviewQuery, ClassificationResultDto>
{
    /// <inheritdoc/>
    public Task<ClassificationResultDto> Handle(ClassifyPreviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClassificationResultDto> HandleCoreAsync(ClassifyPreviewQuery request, CancellationToken cancellationToken)
    {
        if (request.PassiveInvoiceId is { } id)
        {
            var invoice = await passiveInvoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EsterometroErrors.PassiveInvoiceNotFound();
            return await classifier.ClassifyPassiveInvoiceAsync(invoice, request.OverrideDocumentType, request.TransactionNature, request.RegularizationTrigger, cancellationToken).ConfigureAwait(false);
        }

        return await classifier.ClassifyAsync(
            new ClassificationInput(request.SupplierCountryCode ?? string.Empty, request.TransactionNature ?? TransactionNatures.Services)
            {
                SourceVatNature = request.SourceVatNature,
                HasCustomsImportBill = request.HasCustomsImportBill,
                SupplierChargedItalianVat = request.SupplierChargedItalianVat,
                RegularizationTrigger = request.RegularizationTrigger,
                OverrideType = request.OverrideDocumentType,
            },
            cancellationToken).ConfigureAwait(false);
    }
}
