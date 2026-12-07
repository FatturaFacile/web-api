// <copyright file="SettledPayable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// What a payment run settled on one supplier document, as the ledger entry of the run needs it.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="InvoiceJournalEntryId">The ledger entry that posted the document, if it was posted.</param>
/// <param name="Cash">The cash paid.</param>
/// <param name="Skonto">The cash discount taken.</param>
public sealed record SettledPayable(Guid SupplierId, Guid? InvoiceJournalEntryId, decimal Cash, decimal Skonto);
