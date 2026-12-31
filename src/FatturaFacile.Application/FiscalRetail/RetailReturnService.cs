// <copyright file="RetailReturnService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// The one path of the returns of till sales: goods back to stock, a return document when the sale had a commercial
/// document, and the money handed back, which lowers the cash expected in the drawer.
/// </summary>
/// <param name="returns">The returns.</param>
/// <param name="returnLines">The returned lines.</param>
/// <param name="orders">The sales.</param>
/// <param name="orderLines">The sale lines.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="terminals">The tills.</param>
/// <param name="stock">The stock coming back.</param>
/// <param name="documents">The return document.</param>
/// <param name="issuer">The day lock of the fiscal documents.</param>
/// <param name="transmitter">The transmission.</param>
/// <param name="feed">The channel feed.</param>
/// <param name="refunds">The refund of the money.</param>
/// <param name="sequence">The numbering.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one return path, injected.")]
[SuppressMessage("Major Code Smell", "S1200:Classes should not be coupled to too many other classes", Justification = "A return touches stock, money and fiscal documents.")]
public sealed class RetailReturnService(
    IRepository<RetailReturn> returns,
    IRepository<RetailReturnLine> returnLines,
    IRepository<PosOrder> orders,
    IRepository<PosOrderLine> orderLines,
    IRepository<PosSession> sessions,
    IRepository<PosTerminal> terminals,
    PosStockReturner stock,
    RetailReturnDocument documents,
    CommercialDocumentIssuer issuer,
    CorrispettiviTransmitter transmitter,
    RetailChannelFeed feed,
    RetailRefunds refunds,
    IDocumentSequence sequence,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
{
    /// <summary>The key of the lock that serializes the returns and invoices of the till sales of a tenant.</summary>
    public const string SaleLock = "retail_sale_lock";

    private const string Series = "retail_return";

    /// <summary>Records a return.</summary>
    /// <param name="request">What to give back.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    public Task<RetailReturnDto> ProcessAsync(RetailReturnRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ProcessCoreAsync(request, cancellationToken);
    }

    private async Task<RetailReturnDto> ProcessCoreAsync(RetailReturnRequest request, CancellationToken cancellationToken)
    {
        var (record, lines, warehouse) = await StoreAsync(request, cancellationToken).ConfigureAwait(false);
        if (record.CommercialDocumentId is { } document)
        {
            await transmitter.TransmitDocumentAsync(document, cancellationToken).ConfigureAwait(false);
        }

        if (warehouse is { } place)
        {
            await feed.StockChangedAsync([.. lines.Select(l => l.ProductId).Distinct()], place, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<RetailReturnDto>(record) with { Lines = [.. lines.Select(mapper.Map<RetailReturnLineDto>)] };
    }

    private async Task<(RetailReturn Record, IReadOnlyList<RetailReturnLine> Lines, Guid? Warehouse)> StoreAsync(RetailReturnRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        // The day first, as the checkout does, then the sales: two returns cannot give back the same goods.
        var today = await issuer.LockTodayAsync(cancellationToken).ConfigureAwait(false);
        _ = await sequence.NextAsync(SaleLock, 0, cancellationToken).ConfigureAwait(false);

        var order = await orders.GetByIdAsync(request.PosSaleId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosOrder), request.PosSaleId);
        if (!PosOrderStatuses.IsSettled(order.Status))
        {
            throw new BusinessRuleViolationException("pos_return_sale_not_returnable", "Only a completed sale can be returned.");
        }

        var (session, terminal) = await TillAsync(request.PosSessionId, cancellationToken).ConfigureAwait(false);
        var origin = await terminals.GetByIdAsync(order.PosTerminalId, cancellationToken).ConfigureAwait(false);
        if (origin is not null && !string.Equals(origin.Jurisdiction, terminal.Jurisdiction, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("pos_return_other_jurisdiction", "The sale was made in another jurisdiction.");
        }

        var sold = (await orderLines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Position)
            .ToList();
        var lines = await LinesAsync(sold, request.Lines, cancellationToken).ConfigureAwait(false);

        var number = await sequence.NextAsync(Series, today.Year, cancellationToken).ConfigureAwait(false);
        var record = new RetailReturn
        {
            PosSaleId = order.Id,
            PosSessionId = session.Id,
            Number = number.Number,
            Reason = request.Reason,
            RefundMethod = request.RefundMethod,
            TotalNet = lines.Sum(l => l.NetAmount),
            TotalTax = lines.Sum(l => l.TaxAmount),
            TotalGross = lines.Sum(l => l.GrossAmount),
            UserId = currentUser.UserId,
        };
        await returns.AddAsync(record, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            line.RetailReturnId = record.Id;
            await returnLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        await refunds.RefundAsync(record, order, session, terminal, cancellationToken).ConfigureAwait(false);
        record.CommercialDocumentId = await documents.StageAsync(order.Id, sold, lines, cancellationToken).ConfigureAwait(false);
        session.LastMovementAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var warehouse = origin?.WarehouseId;
        if (warehouse is { } place)
        {
            await stock.ReturnAsync(order, record, place, sold, lines, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return (record, lines, warehouse);
    }

    private async Task<(PosSession Session, PosTerminal Terminal)> TillAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false)
            ?? throw new FieldRuleViolationException("pos_reference_not_found", "pos_session_id", "The selected record does not exist.");
        if (!string.Equals(session.Status, PosSessionStatuses.Open, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("pos_session_not_open", "The session is not open.");
        }

        // A deleted till cannot hold an open shift, so it exists.
        var terminal = (await terminals.GetByIdAsync(session.PosTerminalId, cancellationToken).ConfigureAwait(false))!;
        return (session, terminal);
    }

    private async Task<IReadOnlyList<RetailReturnLine>> LinesAsync(List<PosOrderLine> sold, IReadOnlyDictionary<Guid, decimal>? requested, CancellationToken cancellationToken)
    {
        var ids = sold.Select(l => l.Id).ToArray();
        var earlier = (await returnLines.ListAsync(l => ids.Contains(l.PosSaleItemId), cancellationToken).ConfigureAwait(false))
            .ToLookup(l => l.PosSaleItemId);
        if (requested?.Keys.Any(k => !ids.Contains(k)) == true)
        {
            throw new BusinessRuleViolationException("pos_return_item_unknown", "The line does not belong to the sale.");
        }

        var lines = new List<RetailReturnLine>();
        foreach (var line in sold)
        {
            IReadOnlyList<RetailReturnLine> given = [.. earlier[line.Id]];
            var open = line.Quantity - given.Sum(l => l.Quantity);
            var quantity = requested is null
                ? open
                : Math.Round(requested.GetValueOrDefault(line.Id), 4, MidpointRounding.AwayFromZero);
            if (requested?.ContainsKey(line.Id) == true && (quantity <= 0m || quantity > open))
            {
                throw new BusinessRuleViolationException("pos_return_quantity_exceeds", "The quantity is above what is left to return.");
            }

            if (quantity > 0m)
            {
                lines.Add(RetailReturnAmounts.Of(line, quantity, given));
            }
        }

        return lines.Count > 0
            ? lines
            : throw new BusinessRuleViolationException("pos_sale_fully_returned", "There is nothing left to return.");
    }
}
