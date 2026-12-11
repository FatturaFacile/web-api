// <copyright file="RecognitionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The outcome of a revenue recognition.
/// </summary>
/// <param name="EntriesCount">The recognition entries written (one per obligation and month).</param>
/// <param name="TotalAmount">The amount recognized.</param>
/// <param name="JournalEntryIds">The ledger entries posted.</param>
/// <param name="Months">The months recognized, as their last day.</param>
/// <param name="Errors">The months that could not be recognized.</param>
public sealed record RecognitionResultDto(int EntriesCount, decimal TotalAmount, IReadOnlyList<Guid> JournalEntryIds, IReadOnlyList<DateOnly> Months, IReadOnlyList<RecognitionErrorDto> Errors);
