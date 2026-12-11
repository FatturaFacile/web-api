// <copyright file="IndexationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// One line of a recalculation sheet: a recurring line with its amount before and after the indexation.
/// </summary>
/// <param name="ItemId">The line of the subscription.</param>
/// <param name="Description">The description of the line.</param>
/// <param name="OldAmount">The recurring amount of one period before.</param>
/// <param name="NewAmount">The recurring amount of one period after.</param>
/// <param name="OldPriceFactor">The price factor before.</param>
/// <param name="NewPriceFactor">The price factor after.</param>
public sealed record IndexationLineDto(Guid ItemId, string Description, decimal OldAmount, decimal NewAmount, decimal OldPriceFactor, decimal NewPriceFactor);
