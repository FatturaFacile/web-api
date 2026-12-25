// <copyright file="DownloadAgreementContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="DownloadAgreementContractQuery"/>.</summary>
/// <param name="files">The file store.</param>
/// <param name="views">The agreement views.</param>
public sealed class DownloadAgreementContractQueryHandler(ITransferPricingFileStore files, AgreementViews views)
    : IRequestHandler<DownloadAgreementContractQuery, AgreementContractFile>
{
    /// <inheritdoc/>
    public Task<AgreementContractFile> Handle(DownloadAgreementContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgreementContractFile> HandleCoreAsync(DownloadAgreementContractQuery request, CancellationToken cancellationToken)
    {
        var agreement = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var path = agreement.ContractAttachmentPath ?? throw TransferPricingErrors.AgreementNotFound();
        var content = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.AgreementNotFound();
        return new AgreementContractFile(Path.GetFileName(path), AgreementContractRules.ContentTypes[Path.GetExtension(path)], content);
    }
}
