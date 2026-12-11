// <copyright file="IndexationProcessResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The outcome of the indexations due.
/// </summary>
/// <param name="Applied">The adjustments applied.</param>
/// <param name="Skipped">The subscriptions whose index is not published yet.</param>
public sealed record IndexationProcessResultDto(int Applied, IReadOnlyList<IndexationSkippedDto> Skipped);
