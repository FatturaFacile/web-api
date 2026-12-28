// <copyright file="FiscalReceiptEmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>A fiscal receipt, void or return handed to a device (table "fiscal_receipt_emissions").</summary>
public sealed class FiscalReceiptEmission : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the till order.</summary>
    public Guid? PosOrderId { get; set; }

    /// <summary>Gets or sets the device.</summary>
    public Guid FiscalDeviceId { get; set; }

    /// <summary>Gets or sets the kind, one of <see cref="FiscalDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = FiscalDocumentTypes.SaleReceipt;

    /// <summary>Gets or sets the Z closure the document belongs to.</summary>
    public int? ZClosureNumber { get; set; }

    /// <summary>Gets or sets the number within the day.</summary>
    public int? ReceiptProgressiveNumber { get; set; }

    /// <summary>Gets or sets the Italian lottery code.</summary>
    public string? LotteryCode { get; set; }

    /// <summary>Gets or sets the tax code of a customer who asks for the invoice.</summary>
    public string? CustomerTaxIdForInvoice { get; set; }

    /// <summary>Gets or sets the reversed document.</summary>
    public Guid? OriginalEmissionId { get; set; }

    /// <summary>Gets or sets the RT serial number of the reversed document.</summary>
    public string? OriginalMatricolaRt { get; set; }

    /// <summary>Gets or sets the business date of the reversed document.</summary>
    public DateOnly? OriginalEmissionDate { get; set; }

    /// <summary>Gets or sets the Z closure of the reversed document.</summary>
    public int? OriginalZClosureNumber { get; set; }

    /// <summary>Gets or sets the number of the reversed document.</summary>
    public int? OriginalReceiptNumber { get; set; }

    /// <summary>Gets or sets the cash taken.</summary>
    public decimal CashAmount { get; set; }

    /// <summary>Gets or sets the electronic payment.</summary>
    public decimal ElectronicAmount { get; set; }

    /// <summary>Gets or sets the cash rounding, rounded minus exact.</summary>
    public decimal CashRoundingDelta { get; set; }

    /// <summary>Gets or sets the total.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the VAT breakdown, as JSON.</summary>
    public string? VatBreakdownJson { get; set; }

    /// <summary>Gets or sets the lines, as JSON.</summary>
    public string? LinesJson { get; set; }

    /// <summary>Gets or sets the reason of a void or return.</summary>
    public string? VoidReason { get; set; }

    /// <summary>Gets or sets the issuing user.</summary>
    public Guid? IssuedByUserId { get; set; }

    /// <summary>Gets or sets the client key that makes retries safe.</summary>
    public string? IdempotencyKey { get; set; }

    /// <summary>Gets or sets the payload for the device.</summary>
    public string? RawRequestPayload { get; set; }

    /// <summary>Gets or sets the answer of the device.</summary>
    public string? RawDeviceResponse { get; set; }

    /// <summary>Gets or sets the state, one of <see cref="FiscalTransmissionStatuses"/>.</summary>
    public string TransmissionStatus { get; set; } = FiscalTransmissionStatuses.Pending;

    /// <summary>Gets or sets the instant the device printed.</summary>
    public DateTime? EmittedAt { get; set; }

    /// <summary>Gets the concurrency version.</summary>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
