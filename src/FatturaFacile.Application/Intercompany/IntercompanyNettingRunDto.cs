// <copyright file="IntercompanyNettingRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A netting run with its items.
/// </summary>
public sealed record IntercompanyNettingRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the first entity.</summary>
    public Guid EntityATenantId { get; init; }

    /// <summary>Gets the second entity.</summary>
    public Guid EntityBTenantId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly AsOfDate { get; init; }

    /// <summary>Gets the netting currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets what the second entity owes the first.</summary>
    public string ReceivableTotal { get; init; } = string.Empty;

    /// <summary>Gets what the first entity owes the second.</summary>
    public string PayableTotal { get; init; } = string.Empty;

    /// <summary>Gets what is left to pay.</summary>
    public string NetAmount { get; init; } = string.Empty;

    /// <summary>Gets who pays.</summary>
    public string NetDirection { get; init; } = string.Empty;

    /// <summary>Gets the conversion difference.</summary>
    public string FxVariance { get; init; } = string.Empty;

    /// <summary>Gets the rounding difference.</summary>
    public string AmountVariance { get; init; } = string.Empty;

    /// <summary>Gets why it was cancelled.</summary>
    public string? CancelReason { get; init; }

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the items.</summary>
    public IReadOnlyList<IntercompanyNettingItemDto> Items { get; init; } = [];
}
