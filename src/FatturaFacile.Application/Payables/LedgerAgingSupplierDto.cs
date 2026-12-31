// <copyright file="LedgerAgingSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The aging of one supplier (Laravel "PayablesAgingService::report": a row of "suppliers").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="TaxId">The VAT number, else the fiscal code, of the supplier.</param>
/// <param name="Buckets">The invoices by aging bucket.</param>
/// <param name="TotalOpen">What is open on the invoices.</param>
/// <param name="TotalOverdue">What is overdue on the invoices.</param>
/// <param name="CreditNotes">The credit notes of the supplier.</param>
/// <param name="HeldTotal">The invoices in dispute or blocked.</param>
/// <param name="ItemsCount">The open items.</param>
/// <param name="Items">The detail lines; empty when the report has no detail.</param>
/// <param name="NetTotal">The open invoices less the credit notes.</param>
/// <param name="Over90">The invoices more than 90 days past due.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel report field by field.")]
public sealed record LedgerAgingSupplierDto(
    Guid SupplierId,
    string? SupplierName,
    string? TaxId,
    IReadOnlyDictionary<string, string> Buckets,
    string TotalOpen,
    string TotalOverdue,
    string CreditNotes,
    string HeldTotal,
    int ItemsCount,
    IReadOnlyList<LedgerAgingLineDto> Items,
    string NetTotal,
    [property: JsonPropertyName("over_90")] string Over90);
