// <copyright file="GeneratePurchaseSuggestionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Generates the purchase suggestions the stock needs ("POST /procurement/purchase-suggestions/generate").
/// </summary>
public sealed record GeneratePurchaseSuggestionsCommand : ICommand<IReadOnlyList<PurchaseSuggestionDto>>, ITransactionalRequest;
