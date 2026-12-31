// <copyright file="GetReceiptPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Receipts;

/// <summary>Handles <see cref="GetReceiptPdfQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="document">The printed form.</param>
public sealed class GetReceiptPdfQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReceipt> receipts,
    ReceiptPdfDocument document)
    : IRequestHandler<GetReceiptPdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var receipt = await receipts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Receipt not found.");
        return await document.RenderAsync(receipt, cancellationToken).ConfigureAwait(false);
    }
}
