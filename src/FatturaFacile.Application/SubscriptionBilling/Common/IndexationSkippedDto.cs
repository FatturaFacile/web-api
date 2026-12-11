// <copyright file="IndexationSkippedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A subscription whose indexation is tried again the next time.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="Reason">Why it was skipped.</param>
public sealed record IndexationSkippedDto(Guid SubscriptionId, string Reason);
