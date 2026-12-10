// <copyright file="DeletePromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Deletes a promotion ("DELETE /api/v1/pricing/promotions/{id}").
/// </summary>
/// <param name="Id">The promotion.</param>
public sealed record DeletePromotionCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
