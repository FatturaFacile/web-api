// <copyright file="WipValuationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>An earned value and work in progress valuation of a project.</summary>
public sealed record WipValuationDto
{
    /// <summary>Gets the valuation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the valuation date.</summary>
    public DateOnly AsOfDate { get; init; }

    /// <summary>Gets the planned value.</summary>
    [FixedScaleDecimal(4)]
    public decimal PvBcws { get; init; }

    /// <summary>Gets the earned value.</summary>
    [FixedScaleDecimal(4)]
    public decimal EvBcwp { get; init; }

    /// <summary>Gets the actual cost.</summary>
    [FixedScaleDecimal(4)]
    public decimal AcAcwp { get; init; }

    /// <summary>Gets the cost variance.</summary>
    [FixedScaleDecimal(4)]
    public decimal Cv { get; init; }

    /// <summary>Gets the schedule variance.</summary>
    [FixedScaleDecimal(4)]
    public decimal Sv { get; init; }

    /// <summary>Gets the cost performance index.</summary>
    [FixedScaleDecimal(4)]
    public decimal Cpi { get; init; }

    /// <summary>Gets the schedule performance index.</summary>
    [FixedScaleDecimal(4)]
    public decimal Spi { get; init; }

    /// <summary>Gets the estimate to complete.</summary>
    [FixedScaleDecimal(4)]
    public decimal Etc { get; init; }

    /// <summary>Gets the estimate at completion.</summary>
    [FixedScaleDecimal(4)]
    public decimal Eac { get; init; }

    /// <summary>Gets the percentage of completion.</summary>
    [FixedScaleDecimal(4)]
    public decimal PocPct { get; init; }

    /// <summary>Gets the work in progress asset.</summary>
    [FixedScaleDecimal(4)]
    public decimal AccruedWipAssetAmount { get; init; }

    /// <summary>Gets the deferred revenue liability.</summary>
    [FixedScaleDecimal(4)]
    public decimal DeferredRevenueLiabilityAmount { get; init; }

    /// <summary>Gets the onerous contract loss provision.</summary>
    [FixedScaleDecimal(4)]
    public decimal OnerousContractLossProvisionAmount { get; init; }

    /// <summary>Gets the accounting standard applied.</summary>
    public string StandardApplied { get; init; } = string.Empty;

    /// <summary>Gets the journal entry, once posted.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the tax schedule and the journal lines.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? TaxSchedulePayload { get; init; }

    /// <summary>Gets a value indicating whether the estimate at completion exceeds the contracted revenue.</summary>
    public bool CfoRedAlertTriggered { get; init; }

    /// <summary>Gets when the valuation was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Builds the answer of a valuation.</summary>
    /// <param name="valuation">The valuation.</param>
    /// <returns>The answer.</returns>
    public static WipValuationDto From(PrjWipValuation valuation)
    {
        ArgumentNullException.ThrowIfNull(valuation);
        return new WipValuationDto
        {
            Id = valuation.Id,
            ProjectId = valuation.ProjectId,
            AsOfDate = valuation.AsOfDate,
            PvBcws = valuation.PvBcws,
            EvBcwp = valuation.EvBcwp,
            AcAcwp = valuation.AcAcwp,
            Cv = valuation.Cv,
            Sv = valuation.Sv,
            Cpi = valuation.Cpi,
            Spi = valuation.Spi,
            Etc = valuation.Etc,
            Eac = valuation.Eac,
            PocPct = valuation.PocPct,
            AccruedWipAssetAmount = valuation.AccruedWipAssetAmount,
            DeferredRevenueLiabilityAmount = valuation.DeferredRevenueLiabilityAmount,
            OnerousContractLossProvisionAmount = valuation.OnerousContractLossProvisionAmount,
            StandardApplied = valuation.StandardApplied,
            JournalEntryId = valuation.JournalEntryId,
            TaxSchedulePayload = valuation.TaxSchedulePayload,
            CfoRedAlertTriggered = valuation.CfoRedAlertTriggered,
            CreatedAt = valuation.CreatedAt,
        };
    }
}
