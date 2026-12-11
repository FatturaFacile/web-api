// <copyright file="LotRecallCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A customer that received an affected lot (always empty for now).
/// </summary>
/// <param name="ContactId">The customer.</param>
/// <param name="DeliveryNotes">The delivery notes that carried the lots.</param>
public sealed record LotRecallCustomerDto(Guid ContactId, IReadOnlyList<Guid> DeliveryNotes);
