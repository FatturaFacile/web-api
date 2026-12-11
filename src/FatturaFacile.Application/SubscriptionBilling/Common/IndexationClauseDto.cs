// <copyright file="IndexationClauseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The indexation clause of a subscription.
/// </summary>
/// <param name="Id">The subscription.</param>
/// <param name="IndexationType">The index, or <see langword="null"/> when the subscription has no clause.</param>
/// <param name="IndexationRatioPct">The share of the index change applied, in percent.</param>
/// <param name="IndexationCapPct">The maximum increase of one adjustment, in percent.</param>
/// <param name="IndexationBaseMonth">The first day of the month the index is measured from.</param>
/// <param name="NextIndexationDate">The day of the next adjustment.</param>
public sealed record IndexationClauseDto(Guid Id, string? IndexationType, decimal IndexationRatioPct, decimal? IndexationCapPct, DateOnly? IndexationBaseMonth, DateOnly? NextIndexationDate);
