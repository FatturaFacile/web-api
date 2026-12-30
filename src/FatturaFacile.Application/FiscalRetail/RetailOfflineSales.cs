// <copyright file="RetailOfflineSales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Takes in the sales a till made offline. The client key of a sale makes a retry safe: it returns the sale already
/// registered. A sale the server cannot accept is kept as a conflict for a manager instead of being lost.
/// </summary>
/// <param name="tickets">The ticket sales.</param>
/// <param name="orders">The orders.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="conflicts">The conflicts.</param>
/// <param name="problems">The problem texts.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetailOfflineSales(
    RetailTicketService tickets,
    IRepository<PosOrder> orders,
    IRepository<PosSession> sessions,
    IRepository<RetailSyncConflict> conflicts,
    PosProblemText problems,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string SessionNotFound = "session_not_found";

    /// <summary>Takes in one sale.</summary>
    /// <param name="sale">The sale, with its client key.</param>
    /// <param name="terminalId">The till that sent it.</param>
    /// <param name="retry">Whether an earlier conflict is being booked again.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<RetailSyncOutcomeDto> IngestAsync(RetailSaleInput sale, Guid? terminalId, bool retry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sale);
        return IngestCoreAsync(sale, terminalId, retry, cancellationToken);
    }

    private async Task<RetailSyncOutcomeDto> IngestCoreAsync(RetailSaleInput sale, Guid? terminalId, bool retry, CancellationToken cancellationToken)
    {
        unitOfWork.DiscardChanges();
        var key = sale.ClientUuid!.Value;
        var conflict = await FindAsync(key, cancellationToken).ConfigureAwait(false);
        var stored = (await orders.ListAsync(o => o.ClientOfflineUuid == key, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(o => PosOrderStatuses.IsSettled(o.Status));
        if (stored is not null)
        {
            await SettleAsync(conflict, cancellationToken).ConfigureAwait(false);
            return new RetailSyncOutcomeDto(key, RetailSyncStatuses.Duplicate, stored.Id, stored.OrderNumber);
        }

        if (conflict is not null && !retry)
        {
            return new RetailSyncOutcomeDto(key, RetailSyncStatuses.Conflict, ConflictId: conflict.Id, Reason: conflict.Message);
        }

        var sessionId = sale.PosSessionId!.Value;
        if (!await sessions.AnyAsync(s => s.Id == sessionId, cancellationToken).ConfigureAwait(false))
        {
            var text = await problems.ConflictAsync("pos_sync_session_not_found", "The session of the sale does not exist.", parameters: null, productId: null, cancellationToken).ConfigureAwait(false);
            return await KeepAsync(sale, terminalId, SessionNotFound, text.Message, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            var sold = await tickets.SellAsync(sale, madeOffline: true, cancellationToken).ConfigureAwait(false);
            await SettleAsync(await FindAsync(key, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
            var status = sold.Created ? RetailSyncStatuses.Created : RetailSyncStatuses.Duplicate;
            return new RetailSyncOutcomeDto(key, status, sold.Order.Id, sold.Order.OrderNumber);
        }
        catch (DomainException problem) when (problem is not ConflictException)
        {
            unitOfWork.DiscardChanges();
            var text = await problems.ConflictAsync(problem, cancellationToken).ConfigureAwait(false);
            var reason = string.Equals(problem.Code, "pos_session_not_open", StringComparison.Ordinal) ? "session_closed" : "invalid_payload";
            return await KeepAsync(sale, terminalId, reason, text.Message, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<RetailSyncConflict?> FindAsync(Guid key, CancellationToken cancellationToken)
    {
        var found = await conflicts.ListAsync(c => c.ClientUuid == key, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : null;
    }

    private async Task SettleAsync(RetailSyncConflict? conflict, CancellationToken cancellationToken)
    {
        if (conflict is null || conflict.ResolvedAt is not null)
        {
            return;
        }

        var tracked = (await conflicts.GetByIdAsync(conflict.Id, cancellationToken).ConfigureAwait(false))!;
        tracked.ResolvedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<RetailSyncOutcomeDto> KeepAsync(RetailSaleInput sale, Guid? terminalId, string reason, string message, CancellationToken cancellationToken)
    {
        var key = sale.ClientUuid!.Value;
        var found = await FindAsync(key, cancellationToken).ConfigureAwait(false);
        var conflict = found is null
            ? new RetailSyncConflict { ClientUuid = key, PosTerminalId = terminalId }
            : (await conflicts.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false))!;
        conflict.Reason = reason;
        conflict.Message = message.Length > 255 ? message[..255] : message;
        conflict.PayloadJson = RetailSyncPayload.Write(sale);
        conflict.ResolvedAt = null;
        if (found is null)
        {
            await conflicts.AddAsync(conflict, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // The same sale arrived twice at the same time: the other request kept the conflict.
            unitOfWork.DiscardChanges();
            conflict = (await FindAsync(key, cancellationToken).ConfigureAwait(false))!;
        }

        return new RetailSyncOutcomeDto(key, RetailSyncStatuses.Conflict, ConflictId: conflict.Id, Reason: conflict.Message);
    }
}
