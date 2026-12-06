// <copyright file="ConvertPurchaseSuggestionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Orders open suggestions: one draft purchase order per supplier ("POST /procurement/purchase-suggestions/convert").
/// </summary>
/// <param name="SuggestionIds">The suggestions to order, as sent by the caller.</param>
public sealed record ConvertPurchaseSuggestionsCommand(IReadOnlyList<Guid>? SuggestionIds) : ICommand<IReadOnlyList<PurchaseOrderDto>>, ITransactionalRequest;
