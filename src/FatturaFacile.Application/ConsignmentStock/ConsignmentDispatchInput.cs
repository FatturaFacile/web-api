// <copyright file="ConsignmentDispatchInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A dispatch to the warehouse of the partner.
/// </summary>
/// <param name="Lines">The lines.</param>
public sealed record ConsignmentDispatchInput(IReadOnlyList<DispatchLineInput> Lines)
{
    /// <summary>Gets our warehouse the goods leave (outbound).</summary>
    public Guid? OriginWarehouseId { get; init; }

    /// <summary>Gets the delivery date; today when omitted.</summary>
    public DateOnly? DeliveryDate { get; init; }

    /// <summary>Gets the delivery note number of the supplier (inbound).</summary>
    public string? SupplierDdtNumber { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
