// <copyright file="ClosePosSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Handles <see cref="ClosePosSessionCommand"/>: in one transaction the shift is closed, the difference computed, the Z report
/// sealed with the next number of the till and the entry booked. Closing a closed shift returns the stored report.
/// </summary>
/// <param name="sessions">The shifts.</param>
/// <param name="terminals">The tills.</param>
/// <param name="reports">The Z reports.</param>
/// <param name="figures">The figures.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="users">The users.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="feed">The channel feed.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one closure, injected.")]
public sealed class ClosePosSessionCommandHandler(
    IRepository<PosSession> sessions,
    IRepository<PosTerminal> terminals,
    IRepository<PosZReport> reports,
    PosFigures figures,
    PosLedger ledger,
    IUserDirectory users,
    PosPresenter presenter,
    RetailChannelFeed feed,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ClosePosSessionCommand, PosCloseResultDto>
{
    /// <inheritdoc/>
    public Task<PosCloseResultDto> Handle(ClosePosSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureDenominations(IReadOnlyList<PosDenominationInput>? denominations, decimal counted)
    {
        if (denominations is null)
        {
            return;
        }

        var sum = denominations.Sum(d => PosTotals.Money(d.Value * d.Count));
        if (sum != counted)
        {
            throw new BusinessRuleViolationException(
                "pos_denomination_mismatch",
                "The notes and coins do not add up to the cash total.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { [nameof(counted)] = counted, [nameof(sum)] = sum });
        }
    }

    private async Task<PosCloseResultDto> HandleCoreAsync(ClosePosSessionCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        if (PosSessionStatuses.IsFinal(session.Status))
        {
            var stored = (await reports.ListAsync(r => r.PosSessionId == session.Id, cancellationToken).ConfigureAwait(false))[0];
            return await ResultAsync(session, stored, cancellationToken).ConfigureAwait(false);
        }

        var counted = PosTotals.Money(request.CountedClosingCash!.Value);
        EnsureDenominations(request.Denominations, counted);
        var data = await figures.LoadAsync(session.Id, cancellationToken).ConfigureAwait(false);
        if (data.ParkedCount > 0)
        {
            throw new BusinessRuleViolationException("pos_parked_orders_pending", "Complete or discard the parked orders before closing.");
        }

        var report = await SealAsync(request, session, data, counted, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        await feed.SessionClosedAsync(session, cancellationToken).ConfigureAwait(false);
        return await ResultAsync(session, report, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PosZReport> SealAsync(ClosePosSessionCommand request, PosSession session, PosShiftData data, decimal counted, CancellationToken cancellationToken)
    {
        // A deleted till cannot hold an open shift, so it exists.
        var terminal = (await terminals.GetByIdAsync(session.PosTerminalId, cancellationToken).ConfigureAwait(false))!;
        var totals = PosFigures.Compute(session, data);
        var expected = totals.Cash.ExpectedClosingCash!.Value;
        var difference = counted - expected;
        var sequence = terminal.LastReportNumber + 1;
        var number = string.Create(CultureInfo.InvariantCulture, $"Z-{terminal.TerminalCode}-{sequence:D6}");

        // Booked before anything of the shift changes: a first-use account is saved on its own.
        var journalId = await ledger.PostAsync(session, data, difference, number, cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        session.Status = journalId is null ? PosSessionStatuses.Closed : PosSessionStatuses.PostedToGl;
        session.ClosingStartedAt ??= now;
        session.ClosedAt = now;
        session.ClosingCash = counted;
        session.ExpectedCash = expected;
        session.CashDifference = difference;
        session.Notes = request.Notes ?? session.Notes;
        session.JournalEntryId = journalId;
        terminal.LastReportNumber = sequence;

        var cashier = await users.FindAsync(session.UserId, cancellationToken).ConfigureAwait(false);
        var payload = PosZReportRows.Serialize(new PosZPayloadDto
        {
            OrdersCount = totals.OrdersCount,
            InvoicedOrdersCount = totals.InvoicedOrdersCount,
            ParkedOrdersCount = totals.ParkedOrdersCount,
            GrossTotal = totals.GrossTotal,
            NetTotal = totals.NetTotal,
            VatTotal = totals.VatTotal,
            RoundingTotal = totals.RoundingTotal,
            ByTender = totals.ByTender,
            VatBreakdown = totals.VatBreakdown,
            Cash = totals.Cash with { CountedClosingCash = counted, CashDifferenceAmount = difference, Denominations = request.Denominations },
            Terminal = new PosReceiptTerminalDto(terminal.Id, terminal.TerminalCode, terminal.Name, terminal.Jurisdiction),
            Cashier = new PosCashierDto(session.UserId, cashier?.Name),
            OpenedAt = session.OpenedAt,
            ClosedAt = now,
            CashMovements = [.. data.Movements.OrderBy(m => m.OccurredAt).Select(m => new PosReportMovementDto(m.Type, m.Amount, m.Reason, m.Reference, m.OccurredAt))],
        });
        var previous = (await reports.ListAsync(r => r.PosTerminalId == terminal.Id && r.SequenceNumber == sequence - 1, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault()?.ContentHash;
        var report = new PosZReport
        {
            PosSessionId = session.Id,
            PosTerminalId = terminal.Id,
            SequenceNumber = sequence,
            ReportNumber = number,
            PayloadJson = payload,
            PreviousHash = previous,
            ContentHash = PosZReportRows.Hash(previous, number, payload),
            JournalEntryId = journalId,
            GeneratedBy = currentUser.UserId,
            GeneratedAt = now,
        };
        await reports.AddAsync(report, cancellationToken).ConfigureAwait(false);
        return report;
    }

    private async Task<PosCloseResultDto> ResultAsync(PosSession session, PosZReport report, CancellationToken cancellationToken) =>
        new(
            await presenter.SessionAsync(session, cancellationToken).ConfigureAwait(false),
            session.CashDifference ?? 0m,
            session.ExpectedCash ?? 0m,
            session.ClosingCash ?? 0m,
            PosZReportRows.From(report),
            session.JournalEntryId);
}
