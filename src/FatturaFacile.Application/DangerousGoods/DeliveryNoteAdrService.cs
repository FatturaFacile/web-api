// <copyright file="DeliveryNoteAdrService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The ADR evaluation and snapshot of delivery notes.</summary>
/// <param name="notes">The delivery notes.</param>
/// <param name="items">Their lines.</param>
/// <param name="summaries">The snapshots.</param>
/// <param name="drivers">The driver certificates.</param>
/// <param name="vehicles">The vehicle profiles.</param>
/// <param name="evaluator">The evaluator.</param>
/// <param name="clock">The clock.</param>
public sealed class DeliveryNoteAdrService(
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> items,
    IRepository<DeliveryNoteAdrSummary> summaries,
    IRepository<AdrDriverCertificate> drivers,
    IRepository<AdrVehicleProfile> vehicles,
    AdrEvaluator evaluator,
    IDateTimeProvider clock)
{
    /// <summary>Finds a delivery note.</summary>
    /// <param name="id">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery note.</returns>
    public async Task<DeliveryNote> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_delivery_note_not_found");

    /// <summary>Gets the snapshot of a note, a new unsaved one when there is none.</summary>
    /// <param name="noteId">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot.</returns>
    public async Task<DeliveryNoteAdrSummary> SummaryAsync(Guid noteId, CancellationToken cancellationToken)
    {
        var found = (await summaries.ListAsync(s => s.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is not null)
        {
            return found;
        }

        var summary = new DeliveryNoteAdrSummary { DeliveryNoteId = noteId, CalculatedAt = clock.UtcNow };
        await summaries.AddAsync(summary, cancellationToken).ConfigureAwait(false);
        return summary;
    }

    /// <summary>Evaluates a note, optionally recording the outcome on its snapshot (saved by the caller).</summary>
    /// <param name="note">The note.</param>
    /// <param name="summary">The snapshot, when there is one.</param>
    /// <param name="language">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<AdrEvaluationDto> EvaluateAsync(DeliveryNote note, DeliveryNoteAdrSummary? summary, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return EvaluateCoreAsync(note, summary, language, cancellationToken);
    }

    private async Task<AdrEvaluationDto> EvaluateCoreAsync(DeliveryNote note, DeliveryNoteAdrSummary? summary, string? language, CancellationToken cancellationToken)
    {
        var noteId = note.Id;
        var rows = (await items.ListAsync(i => i.DeliveryNoteId == noteId && i.ProductId != null, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Position)
            .Select(i => new AdrLoadRow(i.Id.ToString("D"), i.ProductId!.Value, i.Quantity, i.Uom, i.Description))
            .ToList();
        var driver = summary?.DriverCertificateId is { } driverId ? await drivers.GetByIdAsync(driverId, cancellationToken).ConfigureAwait(false) : null;
        var vehicle = summary?.VehicleProfileId is { } vehicleId
            ? await vehicles.GetByIdAsync(vehicleId, cancellationToken).ConfigureAwait(false)
            : null;
        if (vehicle is null && note.CarrierLicensePlate is { } plate)
        {
            vehicle = (await vehicles.ListAsync(v => v.LicensePlate == plate, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        var date = note.DepartureTime is { } departure ? DateOnly.FromDateTime(departure) : note.Date;
        var result = await evaluator.EvaluateAsync(rows, driver, vehicle, date, language, cancellationToken).ConfigureAwait(false);
        if (summary is not null && result.HasDangerousGoods)
        {
            summary.TotalAdrPoints = result.Points.TotalPoints;
            summary.Is1000PointsExempt = result.Points.Is1000PointsExempt;
            summary.HasMixedLoadingViolation = result.Blocked;
            summary.RestrictiveTunnelCode = result.Points.RestrictiveTunnelCode;
            summary.CategoryBreakdownJson = JsonSerializer.Serialize(result.Points.CategoryBreakdown);
            summary.DriverAdrValid = result.Driver.Valid;
            summary.AdrValidationWarningsJson = JsonSerializer.Serialize(result.Warnings);
            summary.CalculatedAt = clock.UtcNow;
        }

        return result;
    }
}
