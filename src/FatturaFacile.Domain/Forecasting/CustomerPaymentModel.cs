// <copyright file="CustomerPaymentModel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Forecasting;

/// <summary>What the ledger says about how a customer pays: the recency-weighted delay after the contractual due date.</summary>
public sealed class CustomerPaymentModel : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the model.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the number of settled invoices behind the model.</summary>
    public int SampleSize { get; set; }

    /// <summary>Gets or sets the weighted average days paid after the due date.</summary>
    public decimal AverageDaysLate { get; set; }

    /// <summary>Gets or sets the weighted standard deviation of the delay.</summary>
    public decimal StdDevDaysLate { get; set; }

    /// <summary>Gets or sets the probability of paying on time, from 0 to 1.</summary>
    public decimal OnTimePaymentProbability { get; set; }

    /// <summary>Gets or sets the days a collection is expected after the due date.</summary>
    public int PredictedCollectionDateOffsetDays { get; set; }

    /// <summary>Gets or sets the risk tier.</summary>
    public string PaymentRiskTier { get; set; } = PaymentRiskTiers.Low;

    /// <summary>Gets or sets when the model was last trained.</summary>
    public DateTime LastTrainedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
