// <copyright file="SddCollectionBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>A collection batch.</summary>
/// <param name="Id">The batch.</param>
/// <param name="BankAccountId">The creditor account.</param>
/// <param name="BatchReference">The reference.</param>
/// <param name="Scheme">CORE or B2B.</param>
/// <param name="CollectionDate">The collection date.</param>
/// <param name="CreditorIdentifier">The creditor identifier.</param>
/// <param name="CbiCuc">The CBI identifier.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ItemsCount">The number of debits.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="MessageId">The message id of the file.</param>
/// <param name="XmlSha256">The hash of the file.</param>
/// <param name="PrenotificationWaived">Whether the notices are waived.</param>
/// <param name="ExportedAt">When it was exported.</param>
/// <param name="SubmittedAt">When it was sent.</param>
/// <param name="Items">The debits, when asked.</param>
/// <param name="CreatedAt">When it was prepared.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SddCollectionBatchDto(
    Guid Id,
    Guid BankAccountId,
    string BatchReference,
    string Scheme,
    DateOnly CollectionDate,
    string CreditorIdentifier,
    string? CbiCuc,
    string Status,
    string Currency,
    int ItemsCount,
    decimal TotalAmount,
    string? MessageId,
    string? XmlSha256,
    bool PrenotificationWaived,
    DateTime? ExportedAt,
    DateTime? SubmittedAt,
    IReadOnlyList<SddCollectionItemDto>? Items,
    DateTime? CreatedAt);
