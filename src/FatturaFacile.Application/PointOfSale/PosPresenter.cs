// <copyright file="PosPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Completes the API shapes of tills and shifts with the values that need a lookup.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="orders">The orders.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PosPresenter(IRepository<PosSession> sessions, IRepository<PosOrder> orders, IQueryExecutor executor, IMapper mapper)
{
    /// <summary>Presents tills with their settings and the shift holding each of them.</summary>
    /// <param name="terminals">The tills.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented tills.</returns>
    public Task<IReadOnlyList<PosTerminalDto>> TerminalsAsync(IReadOnlyList<PosTerminal> terminals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(terminals);
        return TerminalsCoreAsync(terminals, cancellationToken);
    }

    /// <summary>Presents one till.</summary>
    /// <param name="terminal">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented till.</returns>
    public async Task<PosTerminalDto> TerminalAsync(PosTerminal terminal, CancellationToken cancellationToken) =>
        (await TerminalsAsync([terminal], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Presents shifts with their order count.</summary>
    /// <param name="rows">The shifts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented shifts.</returns>
    public Task<IReadOnlyList<PosSessionDto>> SessionsAsync(IReadOnlyList<PosSession> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return SessionsCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one shift.</summary>
    /// <param name="session">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented shift.</returns>
    public async Task<PosSessionDto> SessionAsync(PosSession session, CancellationToken cancellationToken) =>
        (await SessionsAsync([session], cancellationToken).ConfigureAwait(false))[0];

    private PosTerminalDto Present(PosTerminal terminal, Dictionary<Guid, Guid> open)
    {
        var dto = mapper.Map<PosTerminalDto>(terminal);
        Guid? holder = open.TryGetValue(terminal.Id, out var session) ? session : null;
        return dto with { Settings = PosTerminalSettings.Of(terminal), OpenSessionId = holder };
    }

    private PosSessionDto Present(PosSession session, int ordersCount)
    {
        var dto = mapper.Map<PosSessionDto>(session) with { OrdersCount = ordersCount };
        return PosSessionStatuses.IsFinal(session.Status)
            ? dto with
            {
                ExpectedClosingCash = session.ExpectedCash ?? 0m,
                CountedClosingCash = session.ClosingCash ?? 0m,
                CashDifferenceAmount = session.CashDifference ?? 0m,
            }
            : dto;
    }

    private async Task<IReadOnlyList<PosTerminalDto>> TerminalsCoreAsync(IReadOnlyList<PosTerminal> terminals, CancellationToken cancellationToken)
    {
        var ids = terminals.Select(t => t.Id).ToArray();
        var holding = await sessions.ListAsync(
            s => ids.Contains(s.PosTerminalId) && (s.Status == PosSessionStatuses.Open || s.Status == PosSessionStatuses.ClosingControl),
            cancellationToken).ConfigureAwait(false);
        var open = holding.GroupBy(s => s.PosTerminalId).ToDictionary(g => g.Key, g => g.First().Id);
        return [.. terminals.Select(t => Present(t, open))];
    }

    private async Task<IReadOnlyList<PosSessionDto>> SessionsCoreAsync(IReadOnlyList<PosSession> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(s => s.Id).ToArray();
        var counts = await executor.ToListAsync(
            orders.Query()
                .Where(o => ids.Contains(o.PosSessionId) && (o.Status == PosOrderStatuses.Paid || o.Status == PosOrderStatuses.Invoiced))
                .GroupBy(o => o.PosSessionId)
                .Select(g => new { Session = g.Key, Count = g.Count() }),
            cancellationToken).ConfigureAwait(false);
        var byId = counts.ToDictionary(c => c.Session, c => c.Count);
        return [.. rows.Select(s => Present(s, byId.GetValueOrDefault(s.Id)))];
    }
}
