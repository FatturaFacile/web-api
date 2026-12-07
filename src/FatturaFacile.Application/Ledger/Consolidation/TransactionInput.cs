// <copyright file="TransactionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An intragroup transaction with the rate that turns its amounts into the group currency.
/// </summary>
/// <param name="Transaction">The transaction.</param>
/// <param name="Rate">The rate of the transaction currency into the group currency on the date of the transaction (1 for the group currency).</param>
public sealed record TransactionInput(IntragroupTransaction Transaction, decimal Rate);
