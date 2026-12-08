// <copyright file="RecordItalianVatGoodsMovementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Records a movement of goods held on account of a third party.
/// </summary>
public sealed record RecordItalianVatGoodsMovementCommand : ICommand<ItalianVatGoodsMovementDto>, ITransactionalRequest
{
    /// <summary>Gets the goods sectional; the first one when not given.</summary>
    public Guid? SectionId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly? MovementDate { get; init; }

    /// <summary>Gets the movement type.</summary>
    public string? MovementType { get; init; }

    /// <summary>Gets the owner of the goods.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the unit ("pz" when not given).</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the value.</summary>
    public decimal? Value { get; init; }

    /// <summary>Gets the accompanying document number.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the accompanying document date.</summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
