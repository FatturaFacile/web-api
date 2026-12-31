// <copyright file="LedgerAgingSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The totals of the aging (Laravel "PayablesAgingService::report": the "summary").
/// </summary>
/// <param name="Buckets">The invoices by aging bucket.</param>
/// <param name="TotalOpen">What is open on the invoices.</param>
/// <param name="TotalOverdue">What is overdue on the invoices.</param>
/// <param name="CreditNotes">The credit notes.</param>
/// <param name="HeldTotal">The invoices in dispute or blocked.</param>
/// <param name="ItemsCount">The open items.</param>
/// <param name="NetTotal">The open invoices less the credit notes.</param>
/// <param name="Over90">The invoices more than 90 days past due.</param>
/// <param name="SuppliersCount">The suppliers in the report.</param>
public sealed record LedgerAgingSummaryDto(
    IReadOnlyDictionary<string, string> Buckets,
    string TotalOpen,
    string TotalOverdue,
    string CreditNotes,
    string HeldTotal,
    int ItemsCount,
    string NetTotal,
    [property: JsonPropertyName("over_90")] string Over90,
    int SuppliersCount);
