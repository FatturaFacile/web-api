// <copyright file="GetGoodsReceiptVoucherQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// Handles <see cref="GetGoodsReceiptVoucherQuery"/>.
/// </summary>
/// <param name="builder">The voucher builder.</param>
public sealed class GetGoodsReceiptVoucherQueryHandler(GoodsReceiptVoucherBuilder builder) : IRequestHandler<GetGoodsReceiptVoucherQuery, GoodsReceiptVoucherDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptVoucherDto> Handle(GetGoodsReceiptVoucherQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(request.Id, cancellationToken);
    }
}
