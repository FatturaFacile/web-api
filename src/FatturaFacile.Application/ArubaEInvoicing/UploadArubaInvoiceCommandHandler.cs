// <copyright file="UploadArubaInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="UploadArubaInvoiceCommand"/>: the file is checked, handed to Aruba and kept as a transmission of the company. A file with
/// problems is refused with every problem; a dry run stops after the checks.
/// </summary>
/// <param name="configurations">The configuration of the company.</param>
/// <param name="preflight">The checks of the file.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="storage">The file storage.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of an upload.")]
public sealed class UploadArubaInvoiceCommandHandler(
    ArubaConfigurationStore configurations,
    ArubaUploadPreflight preflight,
    IArubaGateway gateway,
    IRepository<ArubaTransmission> transmissions,
    ArubaFileStorage storage,
    ArubaTransmissionPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UploadArubaInvoiceCommand, ArubaUploadResultDto>
{
    /// <inheritdoc/>
    public Task<ArubaUploadResultDto> Handle(UploadArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaUploadResultDto> HandleCoreAsync(UploadArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        if (!ArubaUploadKinds.All.Contains(request.Kind, StringComparer.Ordinal))
        {
            throw ArubaErrors.UploadKindNotFound();
        }

        _ = await configurations.FindEnabledAsync(cancellationToken).ConfigureAwait(false);
        var fileName = Path.GetFileName(request.FileName.AsSpan()).ToString();
        var content = request.Content!.Value;
        var check = preflight.Check(request.Kind, fileName, content, request.SkipExtraSchema, request.SenderVat);
        if (check.Problems.Count > 0)
        {
            throw ArubaErrors.InvalidUpload(check.Problems);
        }

        var valid = new ArubaPreflightDto(Valid: true, []);
        if (request.DryRun)
        {
            return new ArubaUploadResultDto(valid, Transmission: null);
        }

        var receipt = await gateway.UploadInvoiceAsync(new ArubaUploadRequest(fileName, content), cancellationToken).ConfigureAwait(false);
        var transmission = Describe(request, check.File!, receipt);
        transmission.XmlPath = await storage.SaveAsync("invoices", $"{transmission.Id:N}.xml", content, cancellationToken).ConfigureAwait(false);
        await transmissions.AddAsync(transmission, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ArubaUploadResultDto(valid, presenter.Present(transmission));
    }

    private ArubaTransmission Describe(UploadArubaInvoiceCommand request, FatturaPaFile file, ArubaUploadReceipt receipt)
    {
        var now = clock.UtcNow;
        var document = file.Documents.FirstOrDefault();
        return new ArubaTransmission
        {
            Direction = ArubaDirections.Out,
            ArubaId = receipt.ArubaId,
            Filename = receipt.Filename,
            Status = ArubaInvoiceStatuses.Processing,
            InvoiceType = document?.DocumentType,
            SenderDescription = file.Supplier.Name,
            SenderVatCode = string.IsNullOrWhiteSpace(request.SenderVat) ? file.Supplier.Vat : request.SenderVat,
            SenderFiscalCode = file.Supplier.FiscalCode,
            ReceiverVatCode = file.RecipientVat,
            ReceiverFiscalCode = file.RecipientFiscalCode,
            InvoiceNumber = document?.Number,
            InvoiceDate = document?.Date,
            TotalDocument = document?.Total,
            IsSigned = string.Equals(request.Kind, ArubaUploadKinds.SignedFile, StringComparison.Ordinal),
            Source = ArubaTransmissionSources.Upload,
            ArubaCreatedAt = now,
            ArubaUpdatedAt = now,
            LastSyncedAt = now,
        };
    }
}
