// <copyright file="SddCollectionItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>A direct debit of a batch.</summary>
/// <param name="Id">The debit.</param>
/// <param name="MandateId">The mandate.</param>
/// <param name="ReceivableItemId">The receivable.</param>
/// <param name="Amount">The amount.</param>
/// <param name="SequenceType">The sequence type.</param>
/// <param name="EndToEndId">The end-to-end id.</param>
/// <param name="RemittanceInfo">The remittance information.</param>
/// <param name="Status">The status.</param>
/// <param name="ReturnReasonCode">The return reason.</param>
/// <param name="ReturnedAt">When it came back.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SddCollectionItemDto(
    Guid Id,
    Guid MandateId,
    Guid ReceivableItemId,
    decimal Amount,
    string SequenceType,
    string EndToEndId,
    string? RemittanceInfo,
    string Status,
    string? ReturnReasonCode,
    DateTime? ReturnedAt);
