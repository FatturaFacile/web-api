// <copyright file="DeleteRebatePromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Deletes a promotion (soft delete, "DELETE /api/v1/rebates/promotions/{id}").
/// </summary>
/// <param name="PromotionId">The promotion.</param>
public sealed record DeleteRebatePromotionCommand(Guid PromotionId) : ICommand<Unit>, ITransactionalRequest;
