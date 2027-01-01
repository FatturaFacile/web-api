// <copyright file="ConsignmentAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// An agreement.
/// </summary>
public sealed record ConsignmentAgreementDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public required string AgreementNumber { get; init; }

    /// <summary>Gets the partner.</summary>
    public required Guid PartnerId { get; init; }

    /// <summary>Gets the partner name.</summary>
    public string? PartnerName { get; init; }

    /// <summary>Gets the direction.</summary>
    public required string Direction { get; init; }

    /// <summary>Gets the type.</summary>
    public required string AgreementType { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public required string FiscalJurisdiction { get; init; }

    /// <summary>Gets the virtual warehouse.</summary>
    public Guid? VirtualLogicalWarehouseId { get; init; }

    /// <summary>Gets the virtual warehouse name.</summary>
    public string? VirtualWarehouseName { get; init; }

    /// <summary>Gets the statutory days.</summary>
    public required int StatutoryMaxDaysLimit { get; init; }

    /// <summary>Gets a value indicating whether the deadline invoices automatically.</summary>
    public required bool AutoInvoiceOnExpiry { get; init; }

    /// <summary>Gets the restock threshold.</summary>
    public decimal? MinStockThreshold { get; init; }

    /// <summary>Gets the restock target.</summary>
    public decimal? MaxStockThreshold { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the open quantity.</summary>
    public required decimal OpenQty { get; init; }

    /// <summary>Gets the open value.</summary>
    public required decimal OpenValue { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
