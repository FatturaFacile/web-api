// <copyright file="ConfirmOwnOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier confirms an order as it was sent.</summary>
/// <param name="Token">The session token.</param>
/// <param name="OrderId">The order.</param>
/// <param name="Input">The confirmation.</param>
/// <param name="Client">The caller.</param>
public sealed record ConfirmOwnOrderCommand(string? Token, Guid OrderId, ConfirmOrderInput Input, SupplierPortalClient? Client) : IRequest<OrderWorkspaceDto>;
