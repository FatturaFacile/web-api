// <copyright file="ResolveQualityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Quality;

/// <summary>
/// Handles <see cref="ResolveQualityCommand"/> (Laravel "QualityResolutionService::resolve"): the released quantity is inspected on the
/// procurement receipts and moves from the quarantine bin to its bin (the chosen one for a downgrade); a rejection moves nothing, the
/// goods wait in quarantine for the return. The receipt is posted once no line waits for the inspection.
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="inspection">The inspection of the procurement receipts.</param>
/// <param name="stock">The stock booker.</param>
/// <param name="views">The view builder.</param>
/// <param name="context">The caller and the clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveQualityCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    ProcurementInspection inspection,
    ReceiptStockBooker stock,
    GoodsReceiptViewBuilder views,
    FulfilmentContext context,
    IUnitOfWork unitOfWork) : IRequestHandler<ResolveQualityCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(ResolveQualityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string StatusOf(string outcome, decimal released) =>
        (string.Equals(outcome, QualityOutcomes.RejectReturn, StringComparison.Ordinal) || released <= 0m, string.Equals(outcome, QualityOutcomes.Downgrade, StringComparison.Ordinal)) switch
        {
            (true, _) => QualityStatuses.RejectedToReturn,
            (_, true) => QualityStatuses.Downgraded,
            _ => QualityStatuses.Passed,
        };

    private async Task<GoodsReceiptDto> HandleCoreAsync(ResolveQualityCommand command, CancellationToken cancellationToken)
    {
        var user = context.UserId ?? throw new UnauthenticatedException();
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.ResolveQuality, cancellationToken).ConfigureAwait(false);
        var line = await book.RequireLineAsync(receipt.Id, command.LineId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(line.QualityStatus, QualityStatuses.PendingInspection, StringComparison.Ordinal))
        {
            throw GoodsReceivingErrors.QualityNotWaiting(line.QualityStatus);
        }

        var outcome = command.Outcome.Value!;
        var rejection = string.Equals(outcome, QualityOutcomes.RejectReturn, StringComparison.Ordinal);
        var quarantined = line.QuarantinedQuantity;
        var released = rejection ? 0m : ToleranceEvaluator.Round(command.Quantity.Value ?? quarantined);
        if (released < 0m || released > quarantined || (!rejection && released <= 0m))
        {
            throw GoodsReceivingErrors.InvalidResolutionQuantity(quarantined);
        }

        Guid? downgradeBin = null;
        if (string.Equals(outcome, QualityOutcomes.Downgrade, StringComparison.Ordinal))
        {
            var chosen = command.DestinationLocationId.Value ?? throw GoodsReceivingErrors.DowngradeNeedsDestination();
            downgradeBin = await stock.RequireBinAsync(receipt.WarehouseId!.Value, chosen, cancellationToken).ConfigureAwait(false);
        }

        await inspection.InspectAsync(line, released, command.Notes.Value, user, cancellationToken).ConfigureAwait(false);
        var target = downgradeBin ?? line.DestinationLocationId;
        if (target is { } bin)
        {
            var entries = await book.TrackingAsync([line.Id], cancellationToken).ConfigureAwait(false);
            await stock.ReleaseAsync(receipt, line, released, bin, entries, cancellationToken).ConfigureAwait(false);
        }

        line.ResolveQuality(StatusOf(outcome, released), released, command.Notes.Value?.Trim(), user, context.UtcNow, downgradeBin);
        var others = await book.LinesAsync(receipt.Id, cancellationToken).ConfigureAwait(false);
        if (!others.Any(l => l.Id != line.Id && string.Equals(l.QualityStatus, QualityStatuses.PendingInspection, StringComparison.Ordinal)))
        {
            receipt.CompleteInspection();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
