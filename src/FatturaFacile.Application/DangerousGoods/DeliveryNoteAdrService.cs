// <copyright file="DeliveryNoteAdrService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Exceptions;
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
    /// <exception cref="EntityNotFoundException">The delivery note does not exist.</exception>
    public async Task<DeliveryNote> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_delivery_note_not_found");

    /// <summary>Gets the ADR data recorded for a delivery note.</summary>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, or null when none was written.</returns>
    public async Task<DeliveryNoteAdrSummary?> FindSummaryAsync(Guid noteId, CancellationToken cancellationToken)
    {
        var found = await summaries.ListAsync(s => s.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0];
    }

    /// <summary>Stages the ADR data of a delivery note with the outcome of its evaluation; the caller saves it.</summary>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="summary">The record already stored, or one that carries a new driver and vehicle; null to open one.</param>
    /// <param name="result">The evaluation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(Guid noteId, DeliveryNoteAdrSummary? summary, AdrEvaluationDto result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);
        return RecordCoreAsync(noteId, summary, result, cancellationToken);
    }

    /// <summary>Evaluates the load of a delivery note with the driver and vehicle of its record.</summary>
    /// <param name="note">The delivery note.</param>
    /// <param name="summary">The record that names the driver and the vehicle, if any.</param>
    /// <param name="language">The wanted language, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<AdrEvaluationDto> EvaluateAsync(DeliveryNote note, DeliveryNoteAdrSummary? summary, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return EvaluateCoreAsync(note, summary, language, cancellationToken);
    }

    private async Task RecordCoreAsync(Guid noteId, DeliveryNoteAdrSummary? summary, AdrEvaluationDto result, CancellationToken cancellationToken)
    {
        var stored = summary is not null && await summaries.AnyAsync(s => s.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false);
        summary ??= new DeliveryNoteAdrSummary { DeliveryNoteId = noteId };
        summary.CalculatedAt = clock.UtcNow;
        if (result.HasDangerousGoods)
        {
            summary.TotalAdrPoints = result.Points.TotalPoints;
            summary.Is1000PointsExempt = result.Points.Is1000PointsExempt;
            summary.HasMixedLoadingViolation = result.MixedLoading.Violations.Count > 0;
            summary.RestrictiveTunnelCode = result.Points.RestrictiveTunnelCode;
            summary.CategoryBreakdownJson = JsonSerializer.Serialize(result.Points.CategoryBreakdown);
            summary.DriverAdrValid = result.Driver.Valid;
            summary.AdrValidationWarningsJson = JsonSerializer.Serialize(result.Warnings);
        }

        if (stored)
        {
            summaries.Update(summary);
        }
        else
        {
            await summaries.AddAsync(summary, cancellationToken).ConfigureAwait(false);
        }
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
        return await evaluator.EvaluateAsync(rows, driver, vehicle, date, language, cancellationToken).ConfigureAwait(false);
    }
}
