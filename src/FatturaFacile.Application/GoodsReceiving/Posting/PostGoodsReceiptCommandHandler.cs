// <copyright file="PostGoodsReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Handles <see cref="PostGoodsReceiptCommand"/>: only a draft can be posted (403 otherwise).
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="poster">The poster.</param>
/// <param name="views">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostGoodsReceiptCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    GoodsReceiptPoster poster,
    GoodsReceiptViewBuilder views,
    IUnitOfWork unitOfWork) : IRequestHandler<PostGoodsReceiptCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(PostGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(PostGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.Post, cancellationToken).ConfigureAwait(false);

        // The posting saves as it goes: the transaction keeps a refused receipt from leaving a part behind.
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await poster.PostAsync(receipt, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
