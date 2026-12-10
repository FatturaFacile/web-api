// <copyright file="CountEntryInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// One entry of a batch of counts recorded by an offline device.
/// </summary>
/// <param name="ClientEntryId">The id the client gave to the entry (required).</param>
/// <param name="SessionLineId">The line (required, one of the tenant).</param>
/// <param name="CountedQuantity">The quantity found (required, not negative).</param>
/// <param name="Notes">The notes (at most 1000 characters).</param>
public sealed record CountEntryInput(Optional<Guid?> ClientEntryId, Optional<Guid?> SessionLineId, Optional<decimal?> CountedQuantity, Optional<string?> Notes);
