// <copyright file="LeaseVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>One measurement of a lease.</summary>
public sealed record LeaseVersionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the lease.</summary>
    public Guid LeaseContractId { get; init; }

    /// <summary>Gets the version number.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the effective date.</summary>
    public DateOnly EffectiveDate { get; init; }

    /// <summary>Gets the first period.</summary>
    public int StartPeriodNumber { get; init; }

    /// <summary>Gets the last period.</summary>
    public int EndPeriodNumber { get; init; }

    /// <summary>Gets the discount rate.</summary>
    public string DiscountRatePercent { get; init; } = "0.000000";

    /// <summary>Gets the payment.</summary>
    public string PaymentAmount { get; init; } = "0.00";

    /// <summary>Gets the liability before.</summary>
    public string LiabilityBefore { get; init; } = "0.00";

    /// <summary>Gets the liability after.</summary>
    public string LiabilityAfter { get; init; } = "0.00";

    /// <summary>Gets the asset before.</summary>
    public string RouBefore { get; init; } = "0.00";

    /// <summary>Gets the asset after.</summary>
    public string RouAfter { get; init; } = "0.00";

    /// <summary>Gets the change of the liability.</summary>
    public string LiabilityAdjustment { get; init; } = "0.00";

    /// <summary>Gets the change of the asset.</summary>
    public string RouAdjustment { get; init; } = "0.00";

    /// <summary>Gets the result recognised.</summary>
    public string ResultAmount { get; init; } = "0.00";

    /// <summary>Gets the undiscounted total.</summary>
    public string TotalUndiscounted { get; init; } = "0.00";

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
