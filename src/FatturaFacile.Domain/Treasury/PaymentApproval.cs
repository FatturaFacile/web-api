// <copyright file="PaymentApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The approval of a payment batch by a signatory, table "payment_approvals" (Laravel "PaymentApproval").
/// </summary>
public sealed class PaymentApproval : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The decision of an approval.</summary>
    public const string Approved = "approved";

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentApproval"/> class, an approval.
    /// </summary>
    /// <param name="paymentBatchId">The batch.</param>
    /// <param name="approverUserId">The signatory.</param>
    /// <param name="signatureHash">The hash that binds the signatory to the batch.</param>
    /// <param name="ipAddress">The address the approval came from, if known.</param>
    /// <param name="reason">Why the batch is approved.</param>
    /// <param name="approvedAt">When the batch was approved.</param>
    public PaymentApproval(Guid paymentBatchId, Guid approverUserId, string signatureHash, string? ipAddress, string reason, DateTime approvedAt)
    {
        PaymentBatchId = paymentBatchId;
        ApproverUserId = approverUserId;
        ApprovalTier = 1;
        SignatureHash = CatalogText.Required(signatureHash, 128, nameof(signatureHash));
        IpAddress = CatalogText.Optional(ipAddress, 45, nameof(ipAddress));
        Decision = Approved;
        DecisionReason = reason;
        ApprovedAt = approvedAt;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentApproval"/> class for the persistence layer.
    /// </summary>
    private PaymentApproval()
    {
        Decision = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the batch.</summary>
    public Guid PaymentBatchId { get; }

    /// <summary>Gets the signatory.</summary>
    public Guid ApproverUserId { get; }

    /// <summary>Gets the level of the approval chain.</summary>
    public int ApprovalTier { get; }

    /// <summary>Gets the hash that binds the signatory to the batch.</summary>
    public string? SignatureHash { get; }

    /// <summary>Gets the address the approval came from.</summary>
    public string? IpAddress { get; }

    /// <summary>Gets the decision.</summary>
    public string Decision { get; }

    /// <summary>Gets why the batch was approved.</summary>
    public string? DecisionReason { get; }

    /// <summary>Gets when the batch was approved.</summary>
    public DateTime ApprovedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
