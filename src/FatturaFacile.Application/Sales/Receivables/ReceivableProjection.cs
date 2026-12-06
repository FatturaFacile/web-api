// <copyright file="ReceivableProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Builds the response DTOs of the credit and receivables entities (the Laravel API resources).
/// </summary>
public static class ReceivableProjection
{
    /// <summary>
    /// Builds the DTO of a credit limit.
    /// </summary>
    /// <param name="limit">The limit.</param>
    /// <returns>The DTO.</returns>
    public static CreditLimitDto ToDto(CreditLimit limit)
    {
        ArgumentNullException.ThrowIfNull(limit);
        return new CreditLimitDto(
            limit.Id,
            limit.CustomerId,
            limit.Currency,
            limit.GrantedLimit,
            limit.InsuredLimit,
            limit.InsuredCover(),
            limit.InsurerName,
            limit.PolicyNumber,
            limit.CoveragePercentage,
            limit.MaxOverdueDays,
            limit.OverdueToleranceAmount,
            limit.ReactionPolicy,
            limit.ValidFrom,
            limit.ValidTo,
            limit.IsActive,
            limit.Notes);
    }

    /// <summary>
    /// Builds the DTO of a credit override.
    /// </summary>
    /// <param name="creditOverride">The override.</param>
    /// <returns>The DTO.</returns>
    public static CreditOverrideDto ToDto(CustomerCreditOverride creditOverride)
    {
        ArgumentNullException.ThrowIfNull(creditOverride);
        return new CreditOverrideDto(
            creditOverride.Id,
            creditOverride.CustomerId,
            creditOverride.Scope,
            creditOverride.Reason,
            creditOverride.AuthorizedBy,
            creditOverride.ExpiresAt,
            creditOverride.RevokedAt,
            creditOverride.RevokeReason,
            creditOverride.CreatedAt);
    }

    /// <summary>
    /// Builds the DTO of a credit profile.
    /// </summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The DTO.</returns>
    public static CustomerCreditProfileDto ToDto(CustomerCreditProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new CustomerCreditProfileDto(
            profile.Id,
            profile.TenantId,
            profile.CustomerId,
            profile.CreditLimit,
            profile.UsedCredit,
            profile.PendingOrdersAmount,
            profile.TotalExposure,
            profile.OverdueAmount,
            profile.MaxOverdueDays,
            profile.CreditStatus,
            profile.RiskRating,
            profile.IsCreditHold,
            profile.HoldReason,
            profile.LastEvaluatedAt,
            profile.CreatedAt,
            profile.UpdatedAt);
    }

    /// <summary>
    /// Builds the DTO of a credit decision.
    /// </summary>
    /// <param name="decision">The decision.</param>
    /// <returns>The DTO.</returns>
    public static CreditDecisionDto ToDto(CreditDecision decision)
    {
        ArgumentNullException.ThrowIfNull(decision);
        return new CreditDecisionDto(
            decision.Outcome.ToWire(),
            decision.Breaches,
            decision.Reason,
            decision.Exposure,
            decision.Limit,
            decision.Overridden,
            decision.ReactionPolicy?.ToWire());
    }

    /// <summary>
    /// Builds the DTO of a credit exposure.
    /// </summary>
    /// <param name="exposure">The exposure.</param>
    /// <returns>The DTO.</returns>
    public static CreditExposureDto ToDto(CreditExposure exposure)
    {
        ArgumentNullException.ThrowIfNull(exposure);
        return new CreditExposureDto(
            exposure.OpenInvoices,
            exposure.UnbilledDeliveryNotes,
            exposure.ConfirmedOrders,
            exposure.UnreconciledPayments,
            exposure.TotalExposure,
            exposure.OverdueAmount,
            exposure.OverdueItems,
            exposure.MaxDaysPastDue);
    }

    /// <summary>
    /// Builds the DTO of an allocation.
    /// </summary>
    /// <param name="allocation">The allocation.</param>
    /// <returns>The DTO.</returns>
    public static ReceivableAllocationDto ToDto(ReceivableSettlement allocation)
    {
        ArgumentNullException.ThrowIfNull(allocation);
        return new ReceivableAllocationDto(
            allocation.Id,
            allocation.ReceivableItemId,
            allocation.SourceType,
            allocation.Origin,
            allocation.SourceId,
            allocation.SourceReference,
            allocation.Amount,
            allocation.ValueDate,
            allocation.Notes,
            allocation.AllocatedBy,
            allocation.ReversedAt);
    }

    /// <summary>
    /// Builds the DTO of an open item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="today">The reference day.</param>
    /// <param name="allocations">The allocations to list, or <see langword="null"/> to omit them.</param>
    /// <returns>The DTO.</returns>
    public static ReceivableItemDto ToDto(ReceivableOpenItem item, DateOnly today, IEnumerable<ReceivableSettlement>? allocations)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new ReceivableItemDto(
            item.Id,
            item.CustomerId,
            item.InvoiceId,
            item.Sequence,
            item.DocumentType,
            item.DocumentNumber,
            item.Currency,
            item.OriginalAmount,
            item.OpenAmount,
            item.OriginalAmount - item.OpenAmount,
            item.IssueDate,
            item.DueDate,
            item.ValueDate,
            item.EffectiveStatus(today),
            item.Status,
            item.DaysPastDue(today),
            item.DisputeReason,
            allocations is null ? null : [.. allocations.Select(ToDto)]);
    }

    /// <summary>
    /// Builds the DTO of a provision posting.
    /// </summary>
    /// <param name="posting">The posting.</param>
    /// <returns>The DTO.</returns>
    public static ProvisionPostingDto ToDto(ReceivableProvisionPosting posting)
    {
        ArgumentNullException.ThrowIfNull(posting);
        JsonElement? breakdown = null;
        if (!string.IsNullOrWhiteSpace(posting.Breakdown))
        {
            using var document = JsonDocument.Parse(posting.Breakdown);
            breakdown = document.RootElement.Clone();
        }

        return new ProvisionPostingDto(
            posting.Id,
            posting.AsOf,
            posting.Currency,
            posting.TotalProvision,
            posting.PreviousProvision,
            posting.AdjustmentAmount,
            posting.JournalEntryId,
            breakdown,
            posting.CreatedAt);
    }

    /// <summary>
    /// Builds the DTO of an entry of the customer sub-ledger.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The DTO.</returns>
    public static CustomerLedgerEntryDto ToDto(CustomerLedgerEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new CustomerLedgerEntryDto(
            entry.Id,
            entry.TenantId,
            entry.CustomerId,
            entry.InvoiceId,
            entry.EntryNumber,
            entry.EntryDate,
            entry.DueDate,
            entry.EntryType,
            entry.DocumentReference,
            entry.DebitAmount,
            entry.CreditAmount,
            entry.BalanceAfter,
            entry.ClearedAmount,
            entry.OutstandingAmount,
            entry.Currency,
            entry.Status);
    }

    /// <summary>
    /// Builds the DTO of a movement of the receivables ledger.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The DTO.</returns>
    public static LedgerMovementDto ToDto(LedgerMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new LedgerMovementDto(
            movement.Date,
            movement.ValueDate ?? movement.Date,
            movement.Kind,
            movement.DocumentType,
            movement.Reference,
            movement.ReceivableItemId ?? Guid.Empty,
            movement.AllocationId,
            movement.Currency,
            movement.Debit,
            movement.Credit,
            movement.DueDate,
            movement.Status ?? string.Empty,
            movement.Balance);
    }
}
