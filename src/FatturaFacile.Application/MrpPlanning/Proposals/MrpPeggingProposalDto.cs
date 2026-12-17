// <copyright file="MrpPeggingProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>A proposal of a pegging tree.</summary>
public sealed record MrpPeggingProposalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid ItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the type.</summary>
    public string ProposalType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the need date.</summary>
    public DateOnly NeedByDate { get; init; }

    /// <summary>Gets the proposals this one raises.</summary>
    public IReadOnlyList<MrpPeggingProposalDto> Children { get; init; } = [];
}
