// <copyright file="ProposalGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>The proposed items of one customer, currency and level: they become one notice.</summary>
public sealed record ProposalGroupDto
{
    /// <summary>Gets the key, "customer:currency:level".</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the level.</summary>
    public int Level { get; init; }

    /// <summary>Gets the open items of the group.</summary>
    public IReadOnlyList<Guid> ReceivableItemIds { get; init; } = [];

    /// <summary>Gets the sum of the open amounts.</summary>
    public decimal Principal { get; init; }

    /// <summary>Gets the sum of the interest.</summary>
    public decimal Interest { get; init; }

    /// <summary>Gets the fee of the level, charged once for the notice.</summary>
    public decimal Fee { get; init; }

    /// <summary>Gets the total of the notice.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the new due date the notice would grant.</summary>
    public DateOnly NewDueDate { get; init; }

    /// <summary>Gets the channels the level allows.</summary>
    public IReadOnlyList<string> Channels { get; init; } = [];

    /// <summary>Gets a value indicating whether the customer has a PEC address.</summary>
    public bool HasPec { get; init; }

    /// <summary>Gets a value indicating whether the customer has an e-mail address.</summary>
    public bool HasEmail { get; init; }

    /// <summary>Gets a value indicating whether the customer has a phone number.</summary>
    public bool HasPhone { get; init; }
}
