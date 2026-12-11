// <copyright file="BillingRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A billing run and its outcome.
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="TenantId">The company.</param>
/// <param name="RunNumber">The number.</param>
/// <param name="PeriodStart">The run day.</param>
/// <param name="PeriodEnd">The run day plus the lookahead.</param>
/// <param name="ExecutionDate">The day the run was made.</param>
/// <param name="TotalSubscriptionsEvaluated">The subscriptions evaluated.</param>
/// <param name="SuccessfulInvoicesCount">The periods invoiced.</param>
/// <param name="FailedInvoicesCount">The subscriptions whose billing failed.</param>
/// <param name="TotalInvoicedAmount">The gross amount invoiced.</param>
/// <param name="Status">The status.</param>
/// <param name="ErrorsLog">The errors, or <see langword="null"/>.</param>
/// <param name="CreatedAt">When the run started.</param>
public sealed record BillingRunDto(
    Guid Id,
    Guid? TenantId,
    string RunNumber,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly ExecutionDate,
    int TotalSubscriptionsEvaluated,
    int SuccessfulInvoicesCount,
    int FailedInvoicesCount,
    decimal TotalInvoicedAmount,
    string Status,
    JsonElement? ErrorsLog,
    DateTime? CreatedAt)
{
    /// <summary>Presents a billing run.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The DTO.</returns>
    public static BillingRunDto From(SubscriptionBillingRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        JsonElement? errors = null;
        if (run.ErrorsLog is { } log)
        {
            using var document = JsonDocument.Parse(log);
            errors = document.RootElement.Clone();
        }

        return new BillingRunDto(run.Id, run.TenantId, run.RunNumber, run.PeriodStart, run.PeriodEnd, run.ExecutionDate, run.TotalSubscriptionsEvaluated, run.SuccessfulInvoicesCount, run.FailedInvoicesCount, run.TotalInvoicedAmount, run.Status, errors, run.CreatedAt);
    }
}
