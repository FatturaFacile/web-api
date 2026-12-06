// <copyright file="PaymentRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A payment run in the shape of the Laravel "PaymentRunResource"; the rows, transfers and offsets are only present when the
/// run is shown or changed, not in the list.
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="RunNumber">The number of the run.</param>
/// <param name="Status">The status of the run.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CutoffDate">The cutoff date.</param>
/// <param name="ExecutionDate">The execution date.</param>
/// <param name="BankAccountId">The bank account the run is paid from.</param>
/// <param name="IncludeSkonto">Whether the cash discount is taken.</param>
/// <param name="NetCreditNotes">Whether credit notes are offset.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Excluded">The invoices left out.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Workflow">The approval workflow.</param>
/// <param name="Items">The rows of the run.</param>
/// <param name="Transfers">The transfers of the run.</param>
/// <param name="Offsets">The credit note offsets of the run.</param>
/// <param name="CreatedAt">When the run was prepared.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]

public sealed record PaymentRunDto(
    Guid Id,
    string RunNumber,
    string Status,
    string Currency,
    DateOnly CutoffDate,
    DateOnly ExecutionDate,
    Guid? BankAccountId,
    bool IncludeSkonto,
    bool NetCreditNotes,
    PaymentRunTotalsDto Totals,
    IReadOnlyList<PaymentRunExcludedDto> Excluded,
    string? Notes,
    PaymentRunWorkflowDto Workflow,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PaymentRunItemDto>? Items,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PaymentRunTransferDto>? Transfers,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PaymentRunOffsetDto>? Offsets,
    string? CreatedAt);
