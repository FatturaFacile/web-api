// <copyright file="DismissPurchaseSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Discards an open purchase suggestion ("POST /procurement/purchase-suggestions/{id}/dismiss").
/// </summary>
/// <param name="Id">The suggestion.</param>
public sealed record DismissPurchaseSuggestionCommand(Guid Id) : ICommand<PurchaseSuggestionDto>, ITransactionalRequest;
