// <copyright file="ProposalItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>An open item of the dunning proposal: what it needs next, or why it is left out.</summary>
public sealed record ProposalItemDto
{
    /// <summary>The proposal status of an item that is due for its next level.</summary>
    public const string Proposed = "proposed";

    /// <summary>The proposal status of an item that must not be dunned.</summary>
    public const string Excluded = "excluded";

    /// <summary>The proposal status of an item that waits for the time of the last notice to pass.</summary>
    public const string Waiting = "waiting";

    /// <summary>Gets the open item.</summary>
    public Guid ReceivableItemId { get; init; }

    /// <summary>Gets the dunning case of the item, if it has one.</summary>
    public Guid? CaseId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>Gets the number of the document of the item.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the open amount.</summary>
    public decimal OpenAmount { get; init; }

    /// <summary>Gets the days overdue; negative before the due date.</summary>
    public int DaysOverdue { get; init; }

    /// <summary>Gets the highest level already notified.</summary>
    public int? CurrentLevel { get; init; }

    /// <summary>Gets the level the next notice would have.</summary>
    public int? ProposedLevel { get; init; }

    /// <summary>Gets the status: proposed, excluded or waiting.</summary>
    public string Status { get; init; } = Waiting;

    /// <summary>Gets why the item is excluded: dispute, a hold type, payment_plan or below_threshold.</summary>
    public string? ExclusionReason { get; init; }

    /// <summary>Gets the day the item can be dunned again.</summary>
    public DateOnly? WaitingUntil { get; init; }

    /// <summary>Gets the interest to charge.</summary>
    public decimal InterestAmount { get; init; }

    /// <summary>Gets the days of delay the interest covers.</summary>
    public int InterestDays { get; init; }

    /// <summary>Gets the annual rate in percent.</summary>
    public decimal InterestRatePercent { get; init; }

    /// <summary>Gets the fee of the level.</summary>
    public decimal FeeAmount { get; init; }

    /// <summary>Gets the open amount plus the interest.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the policy that applies.</summary>
    public Guid? PolicyId { get; init; }
}
