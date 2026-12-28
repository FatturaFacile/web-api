// <copyright file="AttachAgreementContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="AttachAgreementContractCommand"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="files">The file store.</param>
/// <param name="views">The agreement views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachAgreementContractCommandHandler(
    IRepository<TransferPricingAgreement> agreements,
    ITransferPricingFileStore files,
    AgreementViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AttachAgreementContractCommand, AgreementDto>
{
    /// <inheritdoc/>
    public Task<AgreementDto> Handle(AttachAgreementContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgreementDto> HandleCoreAsync(AttachAgreementContractCommand request, CancellationToken cancellationToken)
    {
        var agreement = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var file = request.File!;
#pragma warning disable CA1308, S4040 // File extensions are stored in lower case.
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
#pragma warning restore CA1308, S4040
        var path = $"transfer-pricing/{agreement.TenantId}/{agreement.Id}/{Guid.CreateVersion7():N}{extension}";
        await files.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
        agreement.ContractAttachmentPath = path;
        agreements.Update(agreement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}
