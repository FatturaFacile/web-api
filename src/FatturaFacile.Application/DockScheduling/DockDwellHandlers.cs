// <copyright file="DockDwellHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Dwell time records, indicators and the demurrage certificate.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="workflow">The workflow.</param>
/// <param name="settings">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class DockDwellHandlers(
    IRepository<DockBooking> bookings,
    DockLedger ledger,
    DockBookingWorkflow workflow,
    DockSettingsReader settings,
    IDateTimeProvider clock)
    : IRequestHandler<ListDwellRecordsQuery, GridPagedResult<DockDwellRecordDto>>,
    IRequestHandler<GetDwellKpisQuery, DockDwellKpisDto>,
    IRequestHandler<GetDwellCertificateQuery, DockCertificateDto>
{
    private const string LegalBasis = "D.Lgs. 286/2005 art. 6-bis";

    /// <inheritdoc/>
    public Task<GridPagedResult<DockDwellRecordDto>> Handle(ListDwellRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockDwellKpisDto> Handle(GetDwellKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockCertificateDto> Handle(GetDwellCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DockDwellRecordDto Record(DockBooking booking, IReadOnlyList<DockMilestone> entries, DockSettingsDto current, DateTime now)
    {
        // A closed visit does not depend on the current instant; an open one is measured up to now.
        var metrics = DockLedger.Metrics(booking, current, now);
        return new DockDwellRecordDto(
            booking.Id,
            booking.BookingReference,
            booking.CarrierCompanyName,
            booking.TractorPlate,
            DockTime.Utc(booking.ScheduledStartAt),
            DockTime.Utc(booking.ScheduledEndAt),
            DockTime.Utc(booking.GateCheckInAt),
            metrics.CarrierDelayMinutes,
            metrics.IsCarrierOutOfWindow,
            metrics.TotalYardDwellMinutes,
            metrics.WaitingBeforeDockMinutes,
            metrics.ActiveOperationMinutes,
            metrics.GracePeriodMinutes,
            metrics.ExcessDwellMinutes,
            metrics.LiabilityClassification,
            DockStatuses.Milestones.ToDictionary(
                m => m,
                m => DockTime.Utc(entries.FirstOrDefault(e => string.Equals(e.Milestone, m, StringComparison.Ordinal))?.OccurredAt),
                StringComparer.Ordinal),
            DockLedger.Verify(entries));
    }

    private async Task<List<DockBooking>> FilterAsync(string? dateFrom, string? dateTo, string? carrier, string? liability, CancellationToken cancellationToken)
    {
        var rows = await bookings.ListAsync(b => b.GateCheckInAt != null, cancellationToken).ConfigureAwait(false);
        var from = DockTime.ParseDay(dateFrom);
        var to = DockTime.ParseDay(dateTo);
        var current = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        bool Arrived(DockBooking booking)
        {
            var day = DockTime.Day(booking.GateCheckInAt!.Value);
            return (from is null || day >= from) && (to is null || day <= to);
        }

        bool Carried(DockBooking booking) =>
            string.IsNullOrEmpty(carrier) || booking.CarrierCompanyName?.Contains(carrier, StringComparison.OrdinalIgnoreCase) == true;

        bool Liable(DockBooking booking) =>
            string.IsNullOrEmpty(liability) || string.Equals(DockLedger.Metrics(booking, current, now).LiabilityClassification, liability, StringComparison.Ordinal);

        return [.. rows.Where(b => Arrived(b) && Carried(b) && Liable(b)).OrderByDescending(b => b.GateCheckInAt)];
    }

    private async Task<GridPagedResult<DockDwellRecordDto>> HandleCoreAsync(ListDwellRecordsQuery request, CancellationToken cancellationToken)
    {
        var kept = await FilterAsync(request.DateFrom, request.DateTo, request.Carrier, request.Liability, cancellationToken).ConfigureAwait(false);
        var size = Math.Clamp(request.PerPage ?? 25, 1, 200);
        var page = Math.Max(1, request.Page ?? 1);
        var current = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var records = new List<DockDwellRecordDto>();
        foreach (var booking in kept.Skip((page - 1) * size).Take(size))
        {
            var entries = await ledger.EntriesAsync(booking.Id, cancellationToken).ConfigureAwait(false);
            records.Add(Record(booking, entries, current, clock.UtcNow));
        }

        return new GridPagedResult<DockDwellRecordDto>(records, kept.Count, page, size);
    }

    private async Task<DockDwellKpisDto> HandleCoreAsync(GetDwellKpisQuery request, CancellationToken cancellationToken)
    {
        var kept = await FilterAsync(request.DateFrom, request.DateTo, request.Carrier, request.Liability, cancellationToken).ConfigureAwait(false);
        var current = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var metrics = kept.ConvertAll(b => DockLedger.Metrics(b, current, now));
        var total = metrics.Count;
        return new DockDwellKpisDto(
            total,
            total == 0 ? 100 : Math.Round(metrics.Count(m => !m.IsCarrierOutOfWindow) * 100m / total, 1, MidpointRounding.AwayFromZero),
            total == 0 ? 0 : Math.Round(metrics.Sum(m => (decimal)m.TotalYardDwellMinutes) / total, 1, MidpointRounding.AwayFromZero),
            metrics.Count(m => m.ExcessDwellMinutes > 0),
            metrics.Count(m => m.ExcessDwellMinutes > 0 && string.Equals(m.LiabilityClassification, DockStatuses.CarrierLateArrivalExcluded, StringComparison.Ordinal)),
            metrics.Count(m => string.Equals(m.LiabilityClassification, DockStatuses.FacilityDelayDemurrageRisk, StringComparison.Ordinal)));
    }

    private async Task<DockCertificateDto> HandleCoreAsync(GetDwellCertificateQuery request, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var entries = await ledger.EntriesAsync(booking.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var record = Record(booking, entries, await settings.GetAsync(cancellationToken).ConfigureAwait(false), now);
        var year = (entries.Count > 0 ? entries[0].OccurredAt : now).Year.ToString(CultureInfo.InvariantCulture);
        var body = new DockCertificateDto(
            now,
            string.Empty,
            $"DTC-{year}-{DockTokens.Hash(booking.Id.ToString())[..8].ToUpperInvariant()}",
            LegalBasis,
            record.GracePeriodMinutes,
            record.LiabilityClassification,
            new DockCertificateAppointmentDto(booking.BookingReference, booking.ReferenceType, booking.ReferenceNumber, booking.PalletCount),
            new DockCertificateCarrierDto(booking.CarrierCompanyName, booking.TractorPlate, booking.TrailerPlate, booking.DriverName),
            [.. entries.Select(e => new DockCertificateMilestoneDto(e.Milestone, DockTime.Utc(e.OccurredAt), e.Hash))],
            new DockCertificateMetricsDto(
                record.ScheduledWindowStart,
                record.ScheduledWindowEnd,
                record.ActualArrivalAt,
                record.CarrierDelayMinutes,
                record.IsCarrierOutOfWindow,
                record.TotalYardDwellMinutes,
                record.WaitingBeforeDockMinutes,
                record.ActiveOperationMinutes,
                record.ExcessDwellMinutes),
            record.ChainValid);
        return body with { IntegrityHash = DockTokens.Hash(DockTime.Write(body with { IssuedAt = default })) };
    }
}
