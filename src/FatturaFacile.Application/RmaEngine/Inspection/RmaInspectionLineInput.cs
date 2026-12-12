// <copyright file="RmaInspectionLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;

namespace FatturaFacile.Application.RmaEngine.Inspection;

/// <summary>
/// A line of the body of a receipt or inspection: what arrived and what to do with the goods.
/// </summary>
public sealed record RmaInspectionLineInput
{
    /// <summary>Gets the line of the return.</summary>
    public Optional<Guid?> LineId { get; init; }

    /// <summary>Gets the received quantity (the approved one when missing).</summary>
    public Optional<decimal?> ReceivedQty { get; init; }

    /// <summary>Gets the disposition of the goods.</summary>
    public Optional<string?> Disposition { get; init; }

    /// <summary>Gets the supplier the goods go back to.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the warehouse the goods are booked into.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the notes of the inspector.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the photos of the inspection.</summary>
    public Optional<IReadOnlyList<RmaPhotoInput>?> Photos { get; init; }
}
