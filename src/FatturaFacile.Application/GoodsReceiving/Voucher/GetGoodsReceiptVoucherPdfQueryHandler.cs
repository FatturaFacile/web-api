// <copyright file="GetGoodsReceiptVoucherPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// Handles <see cref="GetGoodsReceiptVoucherPdfQuery"/>: the voucher is rendered in the language of the request.
/// </summary>
/// <param name="builder">The voucher builder.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class GetGoodsReceiptVoucherPdfQueryHandler(GoodsReceiptVoucherBuilder builder, GoodsReceiptVoucherRenderer renderer)
    : IRequestHandler<GetGoodsReceiptVoucherPdfQuery, GoodsReceiptVoucherFile>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptVoucherFile> Handle(GetGoodsReceiptVoucherPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<GoodsReceiptVoucherFile> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var voucher = await builder.BuildAsync(id, cancellationToken).ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(voucher, cancellationToken).ConfigureAwait(false);
        return new GoodsReceiptVoucherFile(pdf, GoodsReceiptVoucherRenderer.FileNameOf(voucher.ReceiptNumber));
    }
}
