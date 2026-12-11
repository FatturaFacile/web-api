// <copyright file="RaiseNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Quality;

/// <summary>
/// Handles <see cref="RaiseNcrCommand"/>: allowed on a receipt waiting for the inspection or already posted (403 otherwise); a line gets
/// one report (409). The quality module is not ported, so the report is stored on the line with a number of the "NCR-" series.
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="views">The view builder.</param>
/// <param name="context">The caller, the clock and the document numbers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RaiseNcrCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    GoodsReceiptViewBuilder views,
    FulfilmentContext context,
    IUnitOfWork unitOfWork) : IRequestHandler<RaiseNcrCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(RaiseNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<GoodsReceiptDto> HandleCoreAsync(RaiseNcrCommand command, CancellationToken cancellationToken)
    {
        var user = context.UserId ?? throw new UnauthenticatedException();
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.RaiseNcr, cancellationToken).ConfigureAwait(false);
        var line = await book.RequireLineAsync(receipt.Id, command.LineId, cancellationToken).ConfigureAwait(false);
        if (line.NcrId is not null)
        {
            throw GoodsReceivingErrors.NcrExists(line.NcrNumber ?? string.Empty);
        }

        var affected = ToleranceEvaluator.Round(command.Quantity.Value ?? line.ReceivedQuantity);
        if (affected <= 0m || affected > line.ReceivedQuantity)
        {
            throw GoodsReceivingErrors.InvalidNcrQuantity(line.ReceivedQuantity);
        }

        var now = context.UtcNow;
        var number = await context.NextNumberAsync(DocumentTypes.GoodsReceivingNcr, now.Year, cancellationToken).ConfigureAwait(false);
        var title = Text(command.Title.Value) ?? string.Create(CultureInfo.InvariantCulture, $"{receipt.ReceiptNumber} / {line.LineNumber}");
        line.RecordNcr(new NcrReport(Guid.NewGuid(), number, command.Severity.Value!, title, Text(command.Description.Value), affected), user, now);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
