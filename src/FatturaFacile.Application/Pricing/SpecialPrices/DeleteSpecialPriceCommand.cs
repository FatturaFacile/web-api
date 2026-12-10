// <copyright file="DeleteSpecialPriceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Deletes a customer special price ("DELETE /api/v1/pricing/special-prices/{id}"); the deletion is written in the price
/// history.
/// </summary>
/// <param name="Id">The special price.</param>
public sealed record DeleteSpecialPriceCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
