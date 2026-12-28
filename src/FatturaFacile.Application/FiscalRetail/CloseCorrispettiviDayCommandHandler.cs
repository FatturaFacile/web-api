// <copyright file="CloseCorrispettiviDayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="CloseCorrispettiviDayCommand"/>.</summary>
/// <param name="days">The daily rows.</param>
/// <param name="sessions">The till sessions.</param>
/// <param name="aggregator">The aggregator.</param>
/// <param name="dayLock">The day lock.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="gateway">The channel.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseCorrispettiviDayCommandHandler(
    IRepository<DailyCorrispettivo> days,
    IRepository<PosSession> sessions,
    CorrispettiviAggregator aggregator,
    CorrispettiviDayLock dayLock,
    CorrispettiviTransmitter transmitter,
    ICorrispettiviGateway gateway,
    ITenantCalendar calendar,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseCorrispettiviDayCommand, IReadOnlyList<CorrispettiviRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CorrispettiviRowDto>> Handle(CloseCorrispettiviDayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CorrispettiviRowDto>> HandleCoreAsync(CloseCorrispettiviDayCommand request, CancellationToken cancellationToken)
    {
        var day = DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (day > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessRuleViolationException("corrispettivi_future_day", "A future day cannot be closed.");
        }

        // Closing a closed day again only resends totals whose transmission failed or stalled.
        await FreezeAsync(day, cancellationToken).ConfigureAwait(false);
        await transmitter.TransmitDayAsync(day, cancellationToken).ConfigureAwait(false);
        var rows = await days.ListAsync(d => d.BusinessDate == day, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.TaxRate).ThenBy(d => d.VatNature, StringComparer.Ordinal).Select(mapper.Map<CorrispettiviRowDto>)];
    }

    private async Task FreezeAsync(DateOnly day, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await dayLock.AcquireAsync(day, cancellationToken).ConfigureAwait(false);
        var frozen = await days.ListAsync(d => d.BusinessDate == day, cancellationToken).ConfigureAwait(false);
        if (frozen.Count > 0)
        {
            if (frozen.All(r => transmitter.CanSend(r.GatewayStatus, r.UpdatedAt)))
            {
                return;
            }

            throw new BusinessRuleViolationException("corrispettivi_day_closed", "This day is already closed.");
        }

        await EnsureNoOpenSessionsAsync(day, cancellationToken).ConfigureAwait(false);
        var totals = await aggregator.BetweenAsync(day, day, cancellationToken).ConfigureAwait(false);
        if (totals.Count == 0)
        {
            throw new BusinessRuleViolationException("corrispettivi_day_empty", "This day has no documents to close.");
        }

        gateway.EnsureAvailable();
        var key = Guid.NewGuid();
        foreach (var total in totals)
        {
            await days.AddAsync(
                new DailyCorrispettivo(day, total.TaxRate, total.VatNature)
                {
                    SalesNet = total.SalesNet,
                    SalesTax = total.SalesTax,
                    SalesGross = total.SalesGross,
                    VoidedGross = total.VoidedGross,
                    ReturnedGross = total.ReturnedGross,
                    TotalNet = total.TotalNet,
                    TotalTax = total.TotalTax,
                    TotalGross = total.TotalGross,
                    DocumentCount = total.DocumentCount,
                    ClosedAt = clock.UtcNow,
                    Gateway = gateway.Name,
                    TransmissionKey = key,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureNoOpenSessionsAsync(DateOnly day, CancellationToken cancellationToken)
    {
        // The takings of a shift reach the documents of its day: a till opened on or before the day must be closed first.
        var running = await sessions.ListAsync(
            s => s.Status == PosSessionStatuses.Open || s.Status == PosSessionStatuses.ClosingControl,
            cancellationToken).ConfigureAwait(false);
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        var open = running.Count(s => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(s.OpenedAt, DateTimeKind.Utc), zone)) <= day);
        if (open > 0)
        {
            throw new BusinessRuleViolationException(
                "corrispettivi_open_sessions",
                "Close the open cash sessions before closing the day.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = open });
        }
    }
}
