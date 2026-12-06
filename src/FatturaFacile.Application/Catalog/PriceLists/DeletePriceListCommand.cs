// <copyright file="DeletePriceListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Deletes a price list and its items ("DELETE /api/v1/catalog/price-lists/{id}").
/// </summary>
/// <param name="Id">The price list identifier.</param>
public sealed record DeletePriceListCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
