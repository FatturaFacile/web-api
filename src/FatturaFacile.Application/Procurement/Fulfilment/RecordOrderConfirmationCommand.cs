// <copyright file="RecordOrderConfirmationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Records the order confirmation of the supplier.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Input">The confirmation.</param>
public sealed record RecordOrderConfirmationCommand(Guid Id, OrderConfirmationInput Input) : ICommand<PurchaseOrderConfirmationDto>, ITransactionalRequest;
