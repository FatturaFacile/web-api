// <copyright file="DeleteDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Deletes a draft delivery note and gives its quantities back to the order lines
/// ("DELETE /api/v1/sales/delivery-notes/{id}"). An issued note has left with the goods: it cannot be deleted. The
/// number stays used: the series never hands a number out twice.
/// </summary>
/// <param name="Id">The delivery note identifier.</param>
public sealed record DeleteDeliveryNoteCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
