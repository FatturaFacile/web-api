// <copyright file="ApproveOrderConfirmationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Approves a supplier confirmation that waited for a review.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="ConfirmationId">The confirmation.</param>
/// <param name="ApplyPrice">Whether the confirmed prices replace the prices of the order lines.</param>
/// <param name="Notes">The notes of the reviewer.</param>
public sealed record ApproveOrderConfirmationCommand(Guid Id, Guid ConfirmationId, bool ApplyPrice, string? Notes) : ICommand<PurchaseOrderConfirmationDto>, ITransactionalRequest;
