// <copyright file="DeferredRunErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// A customer the deferred billing run could not invoice, with the delivery notes it left unbilled.
/// </summary>
/// <param name="ContactId">The customer.</param>
/// <param name="DeliveryNoteIds">The delivery notes of the refused group.</param>
/// <param name="Message">Why the group was refused.</param>
public sealed record DeferredRunErrorDto(Guid ContactId, IReadOnlyList<Guid> DeliveryNoteIds, string Message);
