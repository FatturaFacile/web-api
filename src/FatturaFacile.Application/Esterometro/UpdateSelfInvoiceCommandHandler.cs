// <copyright file="UpdateSelfInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Handles <see cref="UpdateSelfInvoiceCommand"/>: the master data changes, a new type or country is classified again, the deadline
/// follows, and the file is rebuilt. A self-invoice that was validated goes back to a draft because its file changed.
/// </summary>
/// <param name="finder">The finder.</param>
/// <param name="lines">The lines.</param>
/// <param name="logs">The history.</param>
/// <param name="classifier">The classifier.</param>
/// <param name="tenants">The company.</param>
/// <param name="finalizer">The builder of the file.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of an amendment.")]
public sealed class UpdateSelfInvoiceCommandHandler(
    SelfInvoiceFinder finder,
    IRepository<SelfInvoiceLine> lines,
    IRepository<SelfInvoiceSdiLog> logs,
    SelfInvoiceClassifier classifier,
    SelfInvoiceTenants tenants,
    SelfInvoiceFinalizer finalizer,
    SelfInvoicePresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateSelfInvoiceCommand, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(UpdateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(Optional<string?> value, string? current) => value.HasValue ? value.Value : current;

    private async Task<SelfInvoiceDto> HandleCoreAsync(UpdateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!SelfInvoiceStateRules.CanEdit(invoice.Status))
        {
            throw EsterometroErrors.SelfInvoiceLocked(invoice.Status);
        }

        var newType = request.DocumentType.Or(fallback: null) ?? invoice.DocumentType;
        var newCountry = request.SupplierCountryCode.Or(fallback: null)?.ToUpperInvariant() ?? invoice.SupplierCountryCode;
        var reclassify = !string.Equals(newType, invoice.DocumentType, StringComparison.Ordinal) || !string.Equals(newCountry, invoice.SupplierCountryCode, StringComparison.Ordinal);
        if (reclassify && invoice.IsVatReconciled)
        {
            throw EsterometroErrors.ReconciledTypeLocked();
        }

        var previous = invoice.Status;
        invoice.DocumentType = newType;
        invoice.SupplierCountryCode = newCountry;
        invoice.OverrideReason = Text(request.OverrideReason, invoice.OverrideReason);
        invoice.SupplierName = request.SupplierName.Or(fallback: null) ?? invoice.SupplierName;
        invoice.SupplierVatNumber = Text(request.SupplierVatNumber, invoice.SupplierVatNumber);
        invoice.SupplierFiscalCode = Text(request.SupplierFiscalCode, invoice.SupplierFiscalCode);
        invoice.SupplierAddress = request.SupplierAddress.HasValue ? SelfInvoiceJson.WriteAddress(request.SupplierAddress.Value) : invoice.SupplierAddress;
        invoice.OriginalInvoiceNumber = Text(request.OriginalInvoiceNumber, invoice.OriginalInvoiceNumber);
        invoice.OriginalInvoiceDate = request.OriginalInvoiceDate.HasValue ? request.OriginalInvoiceDate.Value : invoice.OriginalInvoiceDate;
        invoice.OriginalSdiIdentifier = Text(request.OriginalSdiIdentifier, invoice.OriginalSdiIdentifier);
        invoice.RecipientCode = request.RecipientCode.Or(fallback: null)?.ToUpperInvariant() ?? invoice.RecipientCode;
        invoice.Notes = Text(request.Notes, invoice.Notes);
        if (reclassify)
        {
            await ReclassifyAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        invoice.XmlContent = null;
        invoice.XmlSha256 = null;
        if (string.Equals(invoice.Status, SelfInvoiceStatuses.Validated, StringComparison.Ordinal))
        {
            invoice.Status = SelfInvoiceStatuses.Draft;
        }

        await finalizer.BuildDraftXmlAsync(invoice, failOnMissingData: false, cancellationToken).ConfigureAwait(false);
        await logs.AddAsync(
            new SelfInvoiceSdiLog { SelfInvoiceId = invoice.Id, EventType = "UPDATED", FromStatus = previous, ToStatus = invoice.Status },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReclassifyAsync(SelfInvoice invoice, CancellationToken cancellationToken)
    {
        var sameParty = SelfInvoiceDocumentTypes.IsSameParty(invoice.DocumentType);
        if (sameParty)
        {
            invoice.SupplierCountryCode = "IT";
            invoice.SupplierName = (await tenants.RequireAsync(cancellationToken).ConfigureAwait(false)).Name;
            invoice.SupplierVatNumber = null;
            invoice.SupplierFiscalCode = null;
        }

        var rows = await lines.ListAsync(l => l.SelfInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var nature = rows.OrderBy(l => l.LineNumber).Select(l => l.TransactionNature).FirstOrDefault() ?? SelfInvoiceDocumentTypes.DefaultTransactionNature(invoice.DocumentType);
        var result = await classifier.ClassifyAsync(
            new ClassificationInput(invoice.SupplierCountryCode, nature) { RegularizationTrigger = invoice.RegularizationTrigger, OverrideType = invoice.DocumentType },
            cancellationToken).ConfigureAwait(false);
        invoice.SupplierRegion = result.SupplierRegion;
        invoice.SoggettoEmittente = result.SoggettoEmittente;
        invoice.SuggestedDocumentType = result.SuggestedDocumentType;
        invoice.IsTypeOverridden = result.IsTypeOverridden;
        invoice.ComplianceWarnings = SelfInvoiceJson.WriteWarnings(result.ComplianceWarnings);
        invoice.TransmissionDeadlineDate = SelfInvoiceDeadlines.ComputeTransmissionDeadline(invoice.DocumentType, invoice.IntegrationDate, invoice.OperationDate, invoice.ReceiptDate, invoice.RegularizationTrigger);
    }
}
