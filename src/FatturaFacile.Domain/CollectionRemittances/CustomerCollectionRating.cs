// <copyright file="CustomerCollectionRating.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The collection rating of a customer, lowered by the unpaid returns.</summary>
public sealed class CustomerCollectionRating : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The points an unpaid return caused by the customer costs.</summary>
    public const int Penalty = 10;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the score, 100 at best.</summary>
    public int Score { get; set; } = 100;

    /// <summary>Gets or sets the number of unpaid returns.</summary>
    public int UnpaidCount { get; set; }

    /// <summary>Gets or sets the total of the unpaid returns.</summary>
    public decimal UnpaidTotalAmount { get; set; }

    /// <summary>Gets or sets the risk status (LOW, MEDIUM, HIGH, BLOCKED).</summary>
    public string RiskStatus { get; set; } = "LOW";

    /// <summary>Gets or sets the day of the last unpaid return.</summary>
    public DateOnly? LastUnpaidAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records an unpaid return; a fault of the customer lowers the score, twice as much from the third one.</summary>
    /// <param name="amount">The amount returned.</param>
    /// <param name="customerFault">Whether the reason is a fault of the customer.</param>
    /// <param name="date">The day of the return.</param>
    public void RecordUnpaid(decimal amount, bool customerFault, DateOnly date)
    {
        UnpaidCount++;
        UnpaidTotalAmount += amount;
        LastUnpaidAt = date;
        if (customerFault)
        {
            Score = Math.Max(0, Score - (UnpaidCount >= 3 ? 2 * Penalty : Penalty));
        }

        RiskStatus = StatusFor(Score, UnpaidCount);
    }

    private static string StatusFor(int score, int unpaidCount) => score switch
    {
        _ when score < 30 || unpaidCount >= 3 => "BLOCKED",
        < 50 => "HIGH",
        < 70 => "MEDIUM",
        _ => "LOW",
    };
}
