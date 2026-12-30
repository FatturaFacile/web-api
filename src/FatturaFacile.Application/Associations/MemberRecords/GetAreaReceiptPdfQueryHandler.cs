// <copyright file="GetAreaReceiptPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Receipts;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="GetAreaReceiptPdfQuery"/>.</summary>
/// <param name="areaTokens">The token resolver.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="document">The printed form.</param>
public sealed class GetAreaReceiptPdfQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationReceipt> receipts,
    ReceiptPdfDocument document)
    : IRequestHandler<GetAreaReceiptPdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetAreaReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetAreaReceiptPdfQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var receipt = await receipts.GetByIdAsync(request.ReceiptId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Receipt not found.");
        _ = access.Subject(receipt.MemberId);
        return await document.RenderAsync(receipt, cancellationToken).ConfigureAwait(false);
    }
}
