// <copyright file="DocumentFlowNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// A document of the flow.
/// </summary>
/// <param name="Key">The key of the node ("type:id").</param>
/// <param name="Type">The type of the document.</param>
/// <param name="Id">The document.</param>
/// <param name="Number">The number of the document.</param>
/// <param name="Status">The status of the document (the matching status for a supplier invoice).</param>
/// <param name="Date">The day of the document ("yyyy-MM-dd").</param>
/// <param name="Amount">The amount with two decimals, when the document has one.</param>
/// <param name="Currency">The currency, when the document has one.</param>
/// <param name="SupplierId">The supplier, when the document has one.</param>
/// <param name="RunId">The current matching run of a supplier invoice.</param>
/// <param name="IsAnchor">Whether this is the document the flow was asked for.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record DocumentFlowNodeDto(
    string Key,
    string Type,
    Guid Id,
    string? Number,
    string? Status,
    string? Date,
    string? Amount,
    string? Currency,
    Guid? SupplierId,
    Guid? RunId,
    bool IsAnchor);
