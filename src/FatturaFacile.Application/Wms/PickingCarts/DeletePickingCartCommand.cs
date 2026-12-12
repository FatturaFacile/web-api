// <copyright file="DeletePickingCartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Removes a picking cart and its compartments ("DELETE /api/v1/wms/picking/carts/{id}"); a cart in use cannot be removed.
/// </summary>
/// <param name="PickingCartId">The cart.</param>
public sealed record DeletePickingCartCommand(Guid PickingCartId) : ICommand<Unit>, ITransactionalRequest;
