// <copyright file="DailyCorrispettiviClosure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>The Z closure of a device day (table "daily_corrispettivi_closures").</summary>
public sealed class DailyCorrispettiviClosure : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the device.</summary>
    public Guid FiscalDeviceId { get; set; }

    /// <summary>Gets or sets the closed day.</summary>
    public DateOnly ClosureDate { get; set; }

    /// <summary>Gets or sets the Z report number.</summary>
    public int ZReportNumber { get; set; }

    /// <summary>Gets or sets the number of sale receipts.</summary>
    public int ReceiptsCount { get; set; }

    /// <summary>Gets or sets the number of voids.</summary>
    public int VoidsCount { get; set; }

    /// <summary>Gets or sets the number of returns.</summary>
    public int ReturnsCount { get; set; }

    /// <summary>Gets or sets the cash total.</summary>
    public decimal TotalCash { get; set; }

    /// <summary>Gets or sets the electronic total.</summary>
    public decimal TotalElectronicPayment { get; set; }

    /// <summary>Gets or sets the total.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the VAT breakdown, as JSON.</summary>
    public string? TotalVatBreakdownJson { get; set; }

    /// <summary>Gets or sets the raw Z report.</summary>
    public string? RawZXmlPayload { get; set; }

    /// <summary>Gets or sets the transmission identifier of the tax authority.</summary>
    public string? AdeTransmissionId { get; set; }

    /// <summary>Gets or sets the transmission state.</summary>
    public string TransmissionStatus { get; set; } = FiscalTransmissionStatuses.Pending;

    /// <summary>Gets or sets why the transmission was refused.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the corrispettivi register entry.</summary>
    public Guid? CorrispettiviRegisterEntryId { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the user who closed the day.</summary>
    public Guid? ClosedByUserId { get; set; }

    /// <summary>Gets or sets when the day was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
