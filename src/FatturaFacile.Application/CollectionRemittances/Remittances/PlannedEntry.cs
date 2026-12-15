// <copyright file="PlannedEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>One receivable of a planned remittance.</summary>
/// <param name="InstallmentId">The installment.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Line">The line of the bank file.</param>
/// <param name="Mandate">The mandate of a direct debit.</param>
/// <param name="Advance">The advance.</param>
public sealed record PlannedEntry(Guid InstallmentId, Guid CustomerId, RemittanceLine Line, DirectDebitMandate? Mandate, decimal Advance);
