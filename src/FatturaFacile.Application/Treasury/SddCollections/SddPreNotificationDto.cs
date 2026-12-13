// <copyright file="SddPreNotificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>An advance notice.</summary>
/// <param name="Id">The notice.</param>
/// <param name="MandateId">The mandate.</param>
/// <param name="ReceivableItemId">The receivable.</param>
/// <param name="MandateReference">The mandate reference.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CollectionDate">The collection date.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Recipient">The address.</param>
/// <param name="Status">sent or failed.</param>
/// <param name="NoticeDays">The notice period.</param>
/// <param name="Error">Why the delivery failed.</param>
/// <param name="NotifiedAt">When it was given.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SddPreNotificationDto(
    Guid Id,
    Guid MandateId,
    Guid ReceivableItemId,
    string MandateReference,
    decimal Amount,
    string Currency,
    DateOnly CollectionDate,
    string Channel,
    string? Recipient,
    string Status,
    int NoticeDays,
    string? Error,
    DateTime NotifiedAt);
