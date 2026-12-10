// <copyright file="BillingRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// A billing run as the API returns it (Laravel "RecurringBillingRunResource").
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="TenantId">The company.</param>
/// <param name="RunType">How the run started.</param>
/// <param name="TargetDate">The day up to which contracts were due.</param>
/// <param name="Status">The state of the run.</param>
/// <param name="ContractsProcessed">The contracts the run looked at.</param>
/// <param name="InvoicesGenerated">The invoices the run generated.</param>
/// <param name="TotalAmount">The gross total of the invoices, with four decimals.</param>
/// <param name="StartedAt">When the run started.</param>
/// <param name="FinishedAt">When the run finished.</param>
/// <param name="Items">What the run did with each contract.</param>
/// <param name="CreatedAt">When the run was created.</param>
public sealed record BillingRunDto(
    Guid Id,
    Guid? TenantId,
    string RunType,
    DateOnly TargetDate,
    string Status,
    int ContractsProcessed,
    int InvoicesGenerated,
    string TotalAmount,
    DateTime StartedAt,
    DateTime? FinishedAt,
    IReadOnlyList<BillingRunItemDto> Items,
    DateTime? CreatedAt);
