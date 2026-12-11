// <copyright file="PreviewSubscriptionIndexationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Gets the recalculation sheet of the indexation of a subscription at a day, without applying it.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="EffectiveDate">The day the adjustment takes effect, or <see langword="null"/> for the next indexation day.</param>
public sealed record PreviewSubscriptionIndexationQuery(Guid SubscriptionId, DateOnly? EffectiveDate) : IQuery<IndexationSheetDto>;
