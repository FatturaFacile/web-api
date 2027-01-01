// <copyright file="ConsignmentMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A movement to write in the register.
/// </summary>
/// <param name="MovementType">The movement type.</param>
/// <param name="LotPositionId">The lot.</param>
/// <param name="ProductId">The product.</param>
/// <param name="EntryDate">The date.</param>
public sealed record ConsignmentMovement(string MovementType, Guid LotPositionId, Guid ProductId, DateOnly EntryDate)
{
    /// <summary>Gets the batch or serial number.</summary>
    public string? BatchOrSerialNumber { get; init; }

    /// <summary>Gets the delivery note number.</summary>
    public string? DdtNumber { get; init; }

    /// <summary>Gets the delivery note date.</summary>
    public DateOnly? DdtDate { get; init; }

    /// <summary>Gets the loaded quantity.</summary>
    public decimal Loaded { get; init; }

    /// <summary>Gets the unloaded quantity.</summary>
    public decimal Unloaded { get; init; }

    /// <summary>Gets the returned quantity.</summary>
    public decimal Returned { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the invoice or order number.</summary>
    public string? InvoiceReference { get; init; }
}
