// <copyright file="CancelDonationReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Handles <see cref="CancelDonationReceiptCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelDonationReceiptCommandHandler(
    IRepository<AssociationDonationReceipt> receipts,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelDonationReceiptCommand, DonationReceiptDto>
{
    /// <inheritdoc/>
    public Task<DonationReceiptDto> Handle(CancelDonationReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DonationReceiptDto> HandleCoreAsync(CancelDonationReceiptCommand request, CancellationToken cancellationToken)
    {
        var receipt = await receipts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Receipt not found.");
        if (receipt.CancelledAt is not null)
        {
            throw AssociationErrors.Conflict("association_finance.receipt_cancelled", "This receipt is already cancelled.");
        }

        receipt.CancelledAt = timeProvider.GetUtcNow().UtcDateTime;
        receipt.CancellationReason = request.Reason;
        receipts.Update(receipt);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DonationMapping.ToDto(receipt, protector);
    }
}
