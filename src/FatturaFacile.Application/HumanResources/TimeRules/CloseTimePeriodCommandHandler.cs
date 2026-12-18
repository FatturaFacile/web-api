// <copyright file="CloseTimePeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="CloseTimePeriodCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="closings">The closings.</param>
/// <param name="events">The clock events.</param>
/// <param name="days">The daily records.</param>
/// <param name="executor">The query executor.</param>
/// <param name="transfer">The transfer to payroll.</param>
/// <param name="audit">The history of the closings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class CloseTimePeriodCommandHandler(
    TimeActors actors,
    IRepository<TimePeriodClosing> closings,
    IRepository<ClockEvent> events,
    IRepository<DailyTimeRecord> days,
    IQueryExecutor executor,
    PayrollTimeTransfer transfer,
    TimeClosingAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<CloseTimePeriodCommand, TimeClosingDto>
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public Task<TimeClosingDto> Handle(CloseTimePeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeClosingDto> HandleCoreAsync(CloseTimePeriodCommand request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var (year, month) = (request.Year.Value!.Value, request.Month.Value!.Value);
        var existing = (await closings.ListAsync(x => x.Year == year && x.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is { IsClosed: true })
        {
            throw TimeRulesErrors.ClosingAlreadyClosed(year, month);
        }

        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var (first, after) = (TimeClock.StartOfDayUtc(from), TimeClock.StartOfDayUtc(to.AddDays(1)));
        var summary = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["clock_events"] = await events.CountAsync(x => x.VoidedAt == null && x.OccurredAt >= first && x.OccurredAt < after, cancellationToken).ConfigureAwait(false),
            ["daily_records"] = await days.CountAsync(x => x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false),
            ["employees"] = (await executor.ToListAsync(events.Query().Where(x => x.VoidedAt == null && x.OccurredAt >= first && x.OccurredAt < after).Select(x => x.UserId).Distinct(), cancellationToken).ConfigureAwait(false)).Count,
        };
        if (request.TransferToPayroll.Or(fallback: null) == true)
        {
            summary["payroll_transfer"] = await transfer.TransferAsync(year, month, cancellationToken).ConfigureAwait(false);
        }

        var closing = existing ?? new TimePeriodClosing { Year = year, Month = month };
        closing.Status = TimePeriodClosing.StatusClosed;
        closing.ClosedAt = clock.GetUtcNow().UtcDateTime;
        closing.ClosedByUserId = actor;
        closing.Summary = JsonSerializer.Serialize(summary, Options);
        if (existing is null)
        {
            await closings.AddAsync(closing, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            closings.Update(closing);
        }

        await audit.ClosedAsync(closing, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeClosingDto>(closing);
    }
}
