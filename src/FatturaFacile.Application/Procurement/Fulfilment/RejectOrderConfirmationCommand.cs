// <copyright file="RejectOrderConfirmationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Rejects a supplier confirmation that waited for a review.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="ConfirmationId">The confirmation.</param>
/// <param name="Reason">The reason of the rejection.</param>
public sealed record RejectOrderConfirmationCommand(Guid Id, Guid ConfirmationId, string? Reason) : ICommand<PurchaseOrderConfirmationDto>, ITransactionalRequest;
