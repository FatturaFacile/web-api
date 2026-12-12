// <copyright file="PaymentBatchApprover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Moves a payment batch through the approval (Laravel "PaymentFactoryService::submitForApproval" and "approveBatch"). The batch is
/// changed but not stored: the caller updates it (or adds it) and saves.
/// </summary>
/// <param name="approvals">The approvals.</param>
/// <param name="clock">The clock.</param>
public sealed class PaymentBatchApprover(IRepository<PaymentApproval> approvals, IDateTimeProvider clock)
{
    /// <summary>The reason recorded for the approval of a signatory.</summary>
    public const string SignatoryReason = "Approved by the signatory";

    /// <summary>
    /// Submits a draft batch to the approval.
    /// </summary>
    /// <param name="batch">The batch.</param>
    /// <exception cref="FieldRuleViolationException">The batch is not a draft.</exception>
    public static void Submit(PaymentBatch batch)
    {
        ArgumentNullException.ThrowIfNull(batch);
        if (!batch.IsIn(PaymentBatchStatuses.Draft))
        {
            throw TreasuryErrors.BatchNotDraft(batch.BatchReference);
        }

        batch.SubmitForApproval();
    }

    /// <summary>
    /// Records the approval of a batch that waits for it, by someone other than the person who prepared it.
    /// </summary>
    /// <param name="batch">The batch.</param>
    /// <param name="approver">The signatory.</param>
    /// <param name="ipAddress">The address the approval came from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the approval is recorded.</returns>
    /// <exception cref="FieldRuleViolationException">The batch does not wait for approval, or the signatory prepared it.</exception>
    public Task ApproveAsync(PaymentBatch batch, Guid approver, string? ipAddress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        AssertCanApprove(batch, approver);
        return RecordAsync(batch, approver, ipAddress, cancellationToken);
    }

    private static void AssertCanApprove(PaymentBatch batch, Guid approver)
    {
        if (!batch.IsIn(PaymentBatchStatuses.PendingApproval))
        {
            throw TreasuryErrors.BatchNotPending(batch.BatchReference);
        }

        if (batch.PreparedBy == approver)
        {
            throw TreasuryErrors.BatchSelfApproval(batch.BatchReference);
        }
    }

    private async Task RecordAsync(PaymentBatch batch, Guid approver, string? ipAddress, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var signature = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(
            string.Create(CultureInfo.InvariantCulture, $"{batch.BatchReference}{batch.TotalAmount}{approver}{now:O}"))));
        await approvals.AddAsync(new PaymentApproval(batch.Id, approver, signature, ipAddress, SignatoryReason, now), cancellationToken).ConfigureAwait(false);
        batch.Approve();
    }
}
