// <copyright file="GetScadenzarioQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>
/// Handles <see cref="GetScadenzarioQuery"/> (Laravel "ScadenzarioService"): the open receivables and payables and the F24 deadlines of
/// the calendar, at most <see cref="MaxEntries"/> entries. The F24 delegations are not part of it yet.
/// </summary>
/// <param name="receivables">The receivables.</param>
/// <param name="payables">The payables.</param>
/// <param name="contacts">The customers and suppliers.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetScadenzarioQueryHandler(
    IRepository<ReceivableOpenItem> receivables,
    IRepository<PayableOpenItem> payables,
    IRepository<Contact> contacts,
    ITenantCalendar calendar)
    : IRequestHandler<GetScadenzarioQuery, ScadenzarioDto>
{
    /// <summary>The most entries answered.</summary>
    public const int MaxEntries = 500;

    private const string In = "in";
    private const string Out = "out";

    /// <inheritdoc/>
    public Task<ScadenzarioDto> Handle(GetScadenzarioQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<ScadenzarioEntryDto> Deadlines(DateOnly from, DateOnly to) =>
        Enumerable.Range(from.Year, to.Year - from.Year + 1)
            .SelectMany(F24DeadlineCalendar.ForYear)
            .Where(d => d.DueDate >= from && d.DueDate <= to)
            .Select(Deadline);

    private static ScadenzarioEntryDto Deadline(F24Deadline d) =>
        new("f24_deadline", $"{d.Kind}:{d.Period}", Out, d.DueDate, Amount: null, "EUR", $"{d.Kind} {d.Period}", Counterparty: null, "planned", Overdue: false)
        {
            DeadlineKind = d.Kind,
            DeadlinePeriod = d.Period,
        };

    private static Dictionary<string, ScadenzarioTotalDto> Summarise(IEnumerable<ScadenzarioEntryDto> entries) =>
        entries.Where(e => e.Amount is not null)
            .GroupBy(e => e.Currency, StringComparer.Ordinal)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var incoming = g.Where(e => string.Equals(e.Direction, In, StringComparison.Ordinal)).Sum(e => e.Amount!.Value);
                    var outgoing = g.Where(e => string.Equals(e.Direction, Out, StringComparison.Ordinal)).Sum(e => e.Amount!.Value);
                    return new ScadenzarioTotalDto(incoming, outgoing, incoming - outgoing);
                },
                StringComparer.Ordinal);

    private async Task<ScadenzarioDto> HandleCoreAsync(GetScadenzarioQuery query, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = ScadenzarioPeriod.Of(query, today);
        var sources = query.Sources.Count == 0 ? ScadenzarioSources.All : query.Sources;
        var entries = new List<ScadenzarioEntryDto>();
        if (sources.Contains(ScadenzarioSources.Receivables, StringComparer.Ordinal))
        {
            entries.AddRange(await ReceivableEntriesAsync(from, to, cancellationToken).ConfigureAwait(false));
        }

        if (sources.Contains(ScadenzarioSources.Payables, StringComparer.Ordinal))
        {
            entries.AddRange(await PayableEntriesAsync(from, to, cancellationToken).ConfigureAwait(false));
        }

        if (sources.Contains(ScadenzarioSources.F24, StringComparer.Ordinal))
        {
            entries.AddRange(Deadlines(from, to));
        }

        var sorted = entries
            .OrderBy(e => e.DueDate)
            .ThenBy(e => e.Source, StringComparer.Ordinal)
            .ThenBy(e => e.Label, StringComparer.Ordinal)
            .Take(MaxEntries)
            .Select(e => e with { Overdue = e.DueDate < today });
        List<ScadenzarioEntryDto> ordered = [.. sorted];
        return new ScadenzarioDto(from, to, ordered, Summarise(ordered), entries.Count > MaxEntries);
    }

    private async Task<Dictionary<Guid, string>> NamesAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken) =>
        (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);

    private async Task<IEnumerable<ScadenzarioEntryDto>> ReceivableEntriesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var paid = ReceivableStatus.Paid.ToWire();
        var writtenOff = ReceivableStatus.WrittenOff.ToWire();
        var items = await receivables.ListAsync(
            r => r.DueDate >= from && r.DueDate <= to && r.OpenAmount > 0m,
            cancellationToken).ConfigureAwait(false);
        items = [.. items.Where(r => !string.Equals(r.Status, paid, StringComparison.Ordinal) && !string.Equals(r.Status, writtenOff, StringComparison.Ordinal))];
        var names = await NamesAsync([.. items.Select(r => r.CustomerId).Distinct()], cancellationToken).ConfigureAwait(false);
        return items.Select(r => new ScadenzarioEntryDto(
            "receivable", r.Id.ToString(), In, r.DueDate, r.OpenAmount, r.Currency, r.DocumentNumber ?? string.Empty, names.GetValueOrDefault(r.CustomerId), r.Status, Overdue: false));
    }

    private async Task<IEnumerable<ScadenzarioEntryDto>> PayableEntriesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var items = await payables.ListAsync(
            p => p.DueDate >= from && p.DueDate <= to && p.OpenAmount > 0m && p.Status != PayableItemStatuses.Paid,
            cancellationToken).ConfigureAwait(false);
        var names = await NamesAsync([.. items.Select(p => p.SupplierId).Distinct()], cancellationToken).ConfigureAwait(false);
        return items.Select(p => new ScadenzarioEntryDto(
            "payable", p.Id.ToString(), Out, p.DueDate, p.OpenAmount, p.Currency, p.DocumentNumber, names.GetValueOrDefault(p.SupplierId), p.Status, Overdue: false));
    }
}
